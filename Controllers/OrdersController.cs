using CareBite.Data;
using CareBite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;

namespace CareBite.Controllers
{
    [Authorize(Roles = "User")]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public OrdersController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.SelectedOptions)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var orderItemIds = orders
                .SelectMany(o => o.OrderItems)
                .Select(oi => oi.Id)
                .ToList();

            var ratedOrderItemIds = await _context.Ratings
                .Where(r => r.UserId == userId && orderItemIds.Contains(r.OrderItemId))
                .Select(r => r.OrderItemId)
                .ToListAsync();

            ViewBag.RatedOrderItemIds = ratedOrderItemIds;

            return View(orders);
        }

        public async Task<IActionResult> Rate(int orderItemId)
        {
            var userId = _userManager.GetUserId(User);

            var orderItem = await _context.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.MenuItem)
                .FirstOrDefaultAsync(oi => oi.Id == orderItemId && oi.Order!.UserId == userId);

            if (orderItem == null)
            {
                return NotFound();
            }

            var alreadyRated = await _context.Ratings
                .AnyAsync(r => r.UserId == userId && r.OrderItemId == orderItemId);

            if (alreadyRated)
            {
                return RedirectToAction(nameof(Index));
            }

            var model = new RatingViewModel
            {
                OrderItemId = orderItem.Id,
                OrderId = orderItem.OrderId,
                MenuItemName = orderItem.MenuItemName,
                Score = 5
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rate(RatingViewModel model)
        {
            var userId = _userManager.GetUserId(User);

            var orderItem = await _context.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.MenuItem)
                .FirstOrDefaultAsync(oi => oi.Id == model.OrderItemId && oi.Order!.UserId == userId);

            if (orderItem == null)
            {
                return NotFound();
            }

            var alreadyRated = await _context.Ratings
                .AnyAsync(r => r.UserId == userId && r.OrderItemId == model.OrderItemId);

            if (alreadyRated)
            {
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                model.MenuItemName = orderItem.MenuItemName;
                model.OrderId = orderItem.OrderId;
                return View(model);
            }

            var rating = new Rating
            {
                UserId = userId,
                CaretakerId = orderItem.MenuItem?.CaretakerId,
                OrderId = orderItem.OrderId,
                OrderItemId = orderItem.Id,
                MenuItemId = orderItem.MenuItemId,
                Score = model.Score,
                Comment = model.Comment,
                CreatedAt = DateTime.Now
            };

            _context.Ratings.Add(rating);

            _context.SystemLogs.Add(new SystemLog
            {
                UserId = userId,
                UserEmail = User.Identity?.Name,
                UserRole = "User",
                Action = "Rating Submitted",
                Description = $"User rated menu item '{orderItem.MenuItemName}' with score {model.Score}/5.",
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> ReceiptPdf(int id)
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

            var pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(40);

                    page.Header()
                        .Text($"CareBite Receipt - Order #{order.Id}")
                        .FontSize(22)
                        .Bold();

                    page.Content().Column(column =>
                    {
                        column.Spacing(10);

                        column.Item().Text($"Order Date: {order.CreatedAt:dd.MM.yyyy HH:mm}");
                        column.Item().Text($"Status: {order.Status}");
                        column.Item().Text($"Payment Status: {order.PaymentStatus}");
                        column.Item().Text($"Payment Card: **** **** **** {order.PaymentLastFourDigits}");

                        column.Item().PaddingVertical(5).LineHorizontal(1);

                        foreach (var item in order.OrderItems)
                        {
                            column.Item().Text(item.MenuItemName).FontSize(14).Bold();
                            column.Item().Text($"Quantity: {item.Quantity}");
                            column.Item().Text($"Item Total: {item.TotalPrice:0.00} TL");

                            if (item.SelectedOptions.Any())
                            {
                                column.Item().Text("Selected Options:").SemiBold();

                                foreach (var option in item.SelectedOptions)
                                {
                                    column.Item().Text($"- {option.OptionName} (+{option.ExtraPrice:0.00} TL)");
                                }
                            }

                            column.Item().PaddingVertical(5).LineHorizontal(1);
                        }

                        column.Item()
                            .AlignRight()
                            .Text($"Grand Total: {order.TotalPrice:0.00} TL")
                            .FontSize(16)
                            .Bold();
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text("This receipt was generated dynamically by CareBite.");
                });
            }).GeneratePdf();

            return File(pdfBytes, "application/pdf", $"Receipt_Order_{order.Id}.pdf");
        }

        public async Task<IActionResult> AgreementPdf(int id)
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

            var pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(40);

                    page.Header()
                        .Text($"CareBite Order Agreement - Order #{order.Id}")
                        .FontSize(22)
                        .Bold();

                    page.Content().Column(column =>
                    {
                        column.Spacing(12);

                        column.Item().Text($"Agreement Date: {DateTime.Now:dd.MM.yyyy HH:mm}");
                        column.Item().Text($"Order Number: #{order.Id}");
                        column.Item().Text($"Order Date: {order.CreatedAt:dd.MM.yyyy HH:mm}");

                        column.Item().PaddingVertical(5).LineHorizontal(1);

                        column.Item().Text("Agreement Text").FontSize(15).Bold();

                        column.Item().Text(
                            "This document confirms that the user completed a simulated payment through the CareBite system. " +
                            "No real payment transaction was processed. This agreement was generated dynamically based on the selected menu items, customization options, and order total.");

                        column.Item().Text("Ordered Items").FontSize(15).Bold();

                        foreach (var item in order.OrderItems)
                        {
                            column.Item().Text($"{item.MenuItemName} - Quantity: {item.Quantity} - Total: {item.TotalPrice:0.00} TL");

                            if (item.SelectedOptions.Any())
                            {
                                foreach (var option in item.SelectedOptions)
                                {
                                    column.Item().Text($"- {option.OptionName} (+{option.ExtraPrice:0.00} TL)");
                                }
                            }
                        }

                        column.Item().PaddingVertical(5).LineHorizontal(1);

                        column.Item()
                            .AlignRight()
                            .Text($"Agreement Total: {order.TotalPrice:0.00} TL")
                            .FontSize(16)
                            .Bold();

                        column.Item().Text("Generated by CareBite Web Application.");
                    });
                });
            }).GeneratePdf();

            return File(pdfBytes, "application/pdf", $"Agreement_Order_{order.Id}.pdf");
        }
    }
}