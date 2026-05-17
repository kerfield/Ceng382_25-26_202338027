using CareBite.Data;
using CareBite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace CareBite.Controllers
{
    [Authorize(Roles = "User")]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string CartSessionKey = "Cart";

        public CartController(ApplicationDbContext context)
        {
            _context = context;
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int menuItemId, List<int>? selectedOptionIds, int quantity = 1)
        {
            if (quantity < 1)
            {
                quantity = 1;
            }

            var menuExists = await _context.MenuItems.AnyAsync(m => m.Id == menuItemId);

            if (!menuExists)
            {
                return NotFound();
            }

            selectedOptionIds ??= new List<int>();
            selectedOptionIds = selectedOptionIds.OrderBy(id => id).Distinct().ToList();

            var cart = GetCart();

            var existingItem = cart.FirstOrDefault(c =>
                c.MenuItemId == menuItemId &&
                c.SelectedOptionIds.OrderBy(id => id).SequenceEqual(selectedOptionIds));

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItemSession
                {
                    MenuItemId = menuItemId,
                    SelectedOptionIds = selectedOptionIds,
                    Quantity = quantity
                });
            }

            SaveCart(cart);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Index()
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

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int index)
        {
            var cart = GetCart();

            if (index >= 0 && index < cart.Count)
            {
                cart.RemoveAt(index);
                SaveCart(cart);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateQuantity(int index, int quantity)
        {
            var cart = GetCart();

            if (index >= 0 && index < cart.Count)
            {
                cart[index].Quantity = quantity < 1 ? 1 : quantity;
                SaveCart(cart);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            SaveCart(new List<CartItemSession>());
            return RedirectToAction(nameof(Index));
        }
    }
}