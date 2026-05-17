using CareBite.Data;
using CareBite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CareBite.Controllers
{
    [Authorize(Roles = "Caretaker")]
    public class MenuItemsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public MenuItemsController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var caretakerId = _userManager.GetUserId(User);

            var menuItems = await _context.MenuItems
                .Where(m => m.CaretakerId == caretakerId)
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();

            return View(menuItems);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var caretakerId = _userManager.GetUserId(User);

            var menuItem = await _context.MenuItems
                .Include(m => m.CustomizationGroups)
                    .ThenInclude(g => g.CustomizationOptions)
                .FirstOrDefaultAsync(m => m.Id == id && m.CaretakerId == caretakerId);

            if (menuItem == null)
            {
                return NotFound();
            }

            return View(menuItem);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MenuItem menuItem, IFormFile? imageFile)
        {
            menuItem.CaretakerId = _userManager.GetUserId(User);
            menuItem.CreatedAt = DateTime.Now;

            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "menu");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                menuItem.ImagePath = "/images/menu/" + fileName;
            }

            if (ModelState.IsValid)
            {
                _context.Add(menuItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(menuItem);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var caretakerId = _userManager.GetUserId(User);

            var menuItem = await _context.MenuItems
                .FirstOrDefaultAsync(m => m.Id == id && m.CaretakerId == caretakerId);

            if (menuItem == null)
            {
                return NotFound();
            }

            return View(menuItem);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MenuItem menuItem, IFormFile? imageFile)
        {
            if (id != menuItem.Id)
            {
                return NotFound();
            }

            var caretakerId = _userManager.GetUserId(User);

            var existingMenuItem = await _context.MenuItems
                .FirstOrDefaultAsync(m => m.Id == id && m.CaretakerId == caretakerId);

            if (existingMenuItem == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                existingMenuItem.Name = menuItem.Name;
                existingMenuItem.Description = menuItem.Description;
                existingMenuItem.Price = menuItem.Price;
                existingMenuItem.LocationName = menuItem.LocationName;
                existingMenuItem.Latitude = menuItem.Latitude;
                existingMenuItem.Longitude = menuItem.Longitude;

                if (imageFile != null && imageFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "menu");

                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    existingMenuItem.ImagePath = "/images/menu/" + fileName;
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(menuItem);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var caretakerId = _userManager.GetUserId(User);

            var menuItem = await _context.MenuItems
                .FirstOrDefaultAsync(m => m.Id == id && m.CaretakerId == caretakerId);

            if (menuItem == null)
            {
                return NotFound();
            }

            return View(menuItem);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var caretakerId = _userManager.GetUserId(User);

            var menuItem = await _context.MenuItems
                .FirstOrDefaultAsync(m => m.Id == id && m.CaretakerId == caretakerId);

            if (menuItem != null)
            {
                _context.MenuItems.Remove(menuItem);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}