using CareBite.Data;
using CareBite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CareBite.Controllers
{
    [Authorize(Roles = "User")]
    public class UserMenusController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserMenusController(ApplicationDbContext context)
        {
            _context = context;
        }

        private double CalculateDistanceKm(double lat1, double lon1, double lat2, double lon2)
        {
            const double earthRadiusKm = 6371;

            var dLat = DegreesToRadians(lat2 - lat1);
            var dLon = DegreesToRadians(lon2 - lon1);

            var a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(DegreesToRadians(lat1)) *
                Math.Cos(DegreesToRadians(lat2)) *
                Math.Sin(dLon / 2) *
                Math.Sin(dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return earthRadiusKm * c;
        }

        private double DegreesToRadians(double degrees)
        {
            return degrees * Math.PI / 180;
        }

        public async Task<IActionResult> Index(double? userLatitude, double? userLongitude, double? maxDistanceKm)
        {
            var menuItems = await _context.MenuItems
                .Include(m => m.Caretaker)
                .Include(m => m.CustomizationGroups)
                    .ThenInclude(g => g.CustomizationOptions)
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();

            var menuItemIds = menuItems.Select(m => m.Id).ToList();

            var ratingStats = await _context.Ratings
                .Where(r => menuItemIds.Contains(r.MenuItemId))
                .GroupBy(r => r.MenuItemId)
                .Select(g => new
                {
                    MenuItemId = g.Key,
                    AverageScore = g.Average(r => r.Score),
                    RatingCount = g.Count()
                })
                .ToListAsync();

            ViewBag.AverageRatings = ratingStats.ToDictionary(r => r.MenuItemId, r => r.AverageScore);
            ViewBag.RatingCounts = ratingStats.ToDictionary(r => r.MenuItemId, r => r.RatingCount);

            var caretakerIds = menuItems
                .Where(m => m.CaretakerId != null)
                .Select(m => m.CaretakerId!)
                .Distinct()
                .ToList();

            var caretakerRatingStats = await _context.Ratings
                .Where(r => r.CaretakerId != null && caretakerIds.Contains(r.CaretakerId))
                .GroupBy(r => r.CaretakerId)
                .Select(g => new
                {
                    CaretakerId = g.Key!,
                    AverageScore = g.Average(r => r.Score),
                    RatingCount = g.Count()
                })
                .ToListAsync();

            ViewBag.CaretakerAverageRatings = caretakerRatingStats.ToDictionary(r => r.CaretakerId, r => r.AverageScore);
            ViewBag.CaretakerRatingCounts = caretakerRatingStats.ToDictionary(r => r.CaretakerId, r => r.RatingCount);

            var model = new MenuLocationViewModel
            {
                UserLatitude = userLatitude,
                UserLongitude = userLongitude,
                MaxDistanceKm = maxDistanceKm
            };

            foreach (var item in menuItems)
            {
                double? distance = null;

                if (userLatitude.HasValue &&
                    userLongitude.HasValue &&
                    item.Latitude.HasValue &&
                    item.Longitude.HasValue)
                {
                    distance = CalculateDistanceKm(
                        userLatitude.Value,
                        userLongitude.Value,
                        item.Latitude.Value,
                        item.Longitude.Value
                    );
                }

                if (maxDistanceKm.HasValue && distance.HasValue && distance.Value > maxDistanceKm.Value)
                {
                    continue;
                }

                model.MenuItems.Add(new MenuItemDistanceViewModel
                {
                    MenuItem = item,
                    DistanceKm = distance
                });
            }

            if (userLatitude.HasValue && userLongitude.HasValue)
            {
                model.MenuItems = model.MenuItems
                    .OrderBy(m => m.DistanceKm ?? double.MaxValue)
                    .ToList();
            }

            return View(model);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var menuItem = await _context.MenuItems
                .Include(m => m.Caretaker)
                .Include(m => m.CustomizationGroups)
                    .ThenInclude(g => g.CustomizationOptions)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (menuItem == null)
            {
                return NotFound();
            }

            var ratingStats = await _context.Ratings
                .Where(r => r.MenuItemId == menuItem.Id)
                .GroupBy(r => r.MenuItemId)
                .Select(g => new
                {
                    AverageScore = g.Average(r => r.Score),
                    RatingCount = g.Count()
                })
                .FirstOrDefaultAsync();

            ViewBag.AverageRating = ratingStats?.AverageScore;
            ViewBag.RatingCount = ratingStats?.RatingCount ?? 0;

            if (!string.IsNullOrEmpty(menuItem.CaretakerId))
            {
                var caretakerRatingStats = await _context.Ratings
                    .Where(r => r.CaretakerId == menuItem.CaretakerId)
                    .GroupBy(r => r.CaretakerId)
                    .Select(g => new
                    {
                        AverageScore = g.Average(r => r.Score),
                        RatingCount = g.Count()
                    })
                    .FirstOrDefaultAsync();

                ViewBag.CaretakerAverageRating = caretakerRatingStats?.AverageScore;
                ViewBag.CaretakerRatingCount = caretakerRatingStats?.RatingCount ?? 0;
            }
            else
            {
                ViewBag.CaretakerAverageRating = null;
                ViewBag.CaretakerRatingCount = 0;
            }

            return View(menuItem);
        }
    }
}