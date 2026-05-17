using CareBite.Data;
using CareBite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace CareBite.Controllers
{
    [Authorize(Roles = "User")]
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private const string CartSessionKey = "Cart";

        public PaymentController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private List<CartItemSession> GetCart()
        {
            var cartJson = HttpContext.Session.GetString(CartSessionKey);

            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItemSession>();
            }

            return JsonSerializer.Deserialize<List<CartItemSession>>(cartJson) ?? new List<CartItemSession>();
        }

        private void SaveCart(List<CartItemSession> cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString(CartSessionKey, cartJson);
        }

        private async Task<CartViewModel> BuildCartViewModel()
        {
            var cart = GetCart();
            var model = new CartViewModel();

            foreach (var cartItem in cart)
            {
                var menuItem = await _context.MenuItems
                    .FirstOrDefaultAsync(m => m.Id == cartItem.MenuItemId);

                if (menuItem == null)
                {
                    continue;
                }

                var selectedOptions = await _context.CustomizationOptions
                    .Where(o => cartItem.SelectedOptionIds.Contains(o.Id))
                    .ToListAsync();

                var singleItemPrice = menuItem.Price + selectedOptions.Sum(o => o.ExtraPrice);

                model.Items.Add(new CartItemViewModel
                {
                    MenuItemId = menuItem.Id,
                    MenuItemName = menuItem.Name,
                    ImagePath = menuItem.ImagePath,
                    BasePrice = menuItem.Price,
                    SelectedOptions = selectedOptions,
                    Quantity = cartItem.Quantity,
                    ItemTotal = singleItemPrice * cartItem.Quantity
                });
            }

            model.GrandTotal = model.Items.Sum(i => i.ItemTotal);

            return model;
        }

        public async Task<IActionResult> Checkout()
        {
            var cartModel = await BuildCartViewModel();

            if (!cartModel.Items.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            var paymentModel = new PaymentViewModel
            {
                Cart = cartModel
            };

            return View(paymentModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(PaymentViewModel model)
        {
            var cartModel = await BuildCartViewModel();
            model.Cart = cartModel;

            if (!cartModel.Items.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            var rawCardNumber = model.CardNumber ?? "";
            var cleanCardNumber = rawCardNumber.Replace(" ", "");

            if (string.IsNullOrWhiteSpace(rawCardNumber) ||
                cleanCardNumber.Length != 16 ||
                !cleanCardNumber.All(char.IsDigit) ||
                rawCardNumber.Any(c => !char.IsDigit(c) && c != ' '))
            {
                ModelState.AddModelError("CardNumber", "Card number must be exactly 16 digits. Spaces are allowed.");
            }

            var rawCvv = model.Cvv ?? "";

            if (string.IsNullOrWhiteSpace(rawCvv) ||
                rawCvv.Length < 3 ||
                rawCvv.Length > 4 ||
                !rawCvv.All(char.IsDigit))
            {
                ModelState.AddModelError("Cvv", "CVV must be 3 or 4 digits.");
            }

            var rawExpirationDate = model.ExpirationDate ?? "";

            if (string.IsNullOrWhiteSpace(rawExpirationDate) ||
                !Regex.IsMatch(rawExpirationDate, @"^(0[1-9]|1[0-2])\/\d{2}$"))
            {
                ModelState.AddModelError("ExpirationDate", "Expiration date must be in MM/YY format.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = _userManager.GetUserId(User);
            
            var lastFourDigits = cleanCardNumber.Length >= 4
                ? cleanCardNumber.Substring(cleanCardNumber.Length - 4)
                : cleanCardNumber;

            var order = new Order
            {
                UserId = userId,
                TotalPrice = cartModel.GrandTotal,
                Status = "Completed",
                PaymentStatus = "Successful",
                PaymentLastFourDigits = lastFourDigits,
                CreatedAt = DateTime.Now
            };

            foreach (var cartItem in cartModel.Items)
            {
                var singleItemPrice = cartItem.BasePrice + cartItem.SelectedOptions.Sum(o => o.ExtraPrice);

                var orderItem = new OrderItem
                {
                    MenuItemId = cartItem.MenuItemId,
                    MenuItemName = cartItem.MenuItemName,
                    UnitPrice = singleItemPrice,
                    Quantity = cartItem.Quantity,
                    TotalPrice = cartItem.ItemTotal
                };

                foreach (var option in cartItem.SelectedOptions)
                {
                    orderItem.SelectedOptions.Add(new OrderItemCustomizationOption
                    {
                        CustomizationOptionId = option.Id,
                        OptionName = option.Name,
                        ExtraPrice = option.ExtraPrice
                    });
                }

                order.OrderItems.Add(orderItem);
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            _context.SystemLogs.Add(new SystemLog
            {
                UserId = userId,
                UserEmail = User.Identity?.Name,
                UserRole = "User",
                Action = "Payment Simulation",
                Description = $"User completed simulated payment and created Order #{order.Id}. Total price: {order.TotalPrice:0.00} TL.",
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                CreatedAt = DateTime.Now
            });

            var userEmail = User.Identity?.Name ?? "unknown-user";

            var orderSummary = string.Join(", ", order.OrderItems.Select(i =>
                $"{i.MenuItemName} x{i.Quantity} ({i.TotalPrice:0.00} TL)"
            ));

            _context.EmailLogs.Add(new EmailLog
            {
                RecipientEmail = userEmail,
                Subject = $"CareBite Order Confirmation - Order #{order.Id}",
                Body = $"Your order has been completed successfully. Order summary: {orderSummary}. Total: {order.TotalPrice:0.00} TL.",
                EmailType = "User Order Confirmation",
                IsSent = true,
                CreatedAt = DateTime.Now
            });

            var caretakerIds = order.OrderItems
                .Select(i => i.MenuItemId)
                .Distinct()
                .ToList();

            var menuItemsForEmail = await _context.MenuItems
                .Include(m => m.Caretaker)
                .Where(m => caretakerIds.Contains(m.Id))
                .ToListAsync();

            foreach (var menu in menuItemsForEmail)
            {
                if (menu.Caretaker != null && !string.IsNullOrEmpty(menu.Caretaker.Email))
                {
                    _context.EmailLogs.Add(new EmailLog
                    {
                        RecipientEmail = menu.Caretaker.Email,
                        Subject = $"CareBite New Order Notification - Order #{order.Id}",
                        Body = $"A user ordered an item from your menu. Order #{order.Id}, total order amount: {order.TotalPrice:0.00} TL.",
                        EmailType = "Caretaker Order Notification",
                        IsSent = true,
                        CreatedAt = DateTime.Now
                    });
                }
            }

            await _context.SaveChangesAsync();

            SaveCart(new List<CartItemSession>());

            return RedirectToAction(nameof(Success), new { id = order.Id });
        }

        public async Task<IActionResult> Success(int id)
        {
            var userId = _userManager.GetUserId(User);

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.SelectedOptions)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
    }
}