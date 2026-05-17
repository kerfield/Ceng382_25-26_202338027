using CareBite.Data;
using CareBite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CareBite.Controllers
{
    [Authorize(Roles = "Caretaker")]
    public class CustomizationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CustomizationsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Manage(int menuItemId)
        {
            var caretakerId = _userManager.GetUserId(User);

            var menuItem = await _context.MenuItems
                .Include(m => m.CustomizationGroups)
                    .ThenInclude(g => g.CustomizationOptions)
                .FirstOrDefaultAsync(m => m.Id == menuItemId && m.CaretakerId == caretakerId);

            if (menuItem == null)
            {
                return NotFound();
            }

            return View(menuItem);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddGroup(int menuItemId, string groupName)
        {
            var caretakerId = _userManager.GetUserId(User);

            var menuItem = await _context.MenuItems
                .FirstOrDefaultAsync(m => m.Id == menuItemId && m.CaretakerId == caretakerId);

            if (menuItem == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(groupName))
            {
                var group = new CustomizationGroup
                {
                    Name = groupName,
                    MenuItemId = menuItemId
                };

                _context.CustomizationGroups.Add(group);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Manage), new { menuItemId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddOption(int groupId, string optionName, decimal extraPrice, bool isRemovable)
        {
            var caretakerId = _userManager.GetUserId(User);

            var group = await _context.CustomizationGroups
                .Include(g => g.MenuItem)
                .FirstOrDefaultAsync(g => g.Id == groupId && g.MenuItem!.CaretakerId == caretakerId);

            if (group == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(optionName))
            {
                var option = new CustomizationOption
                {
                    Name = optionName,
                    ExtraPrice = extraPrice,
                    IsRemovable = isRemovable,
                    CustomizationGroupId = groupId
                };

                _context.CustomizationOptions.Add(option);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Manage), new { menuItemId = group.MenuItemId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteGroup(int groupId)
        {
            var caretakerId = _userManager.GetUserId(User);

            var group = await _context.CustomizationGroups
                .Include(g => g.MenuItem)
                .FirstOrDefaultAsync(g => g.Id == groupId && g.MenuItem!.CaretakerId == caretakerId);

            if (group == null)
            {
                return NotFound();
            }

            var menuItemId = group.MenuItemId;

            _context.CustomizationGroups.Remove(group);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Manage), new { menuItemId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteOption(int optionId)
        {
            var caretakerId = _userManager.GetUserId(User);

            var option = await _context.CustomizationOptions
                .Include(o => o.CustomizationGroup)
                    .ThenInclude(g => g!.MenuItem)
                .FirstOrDefaultAsync(o => o.Id == optionId && o.CustomizationGroup!.MenuItem!.CaretakerId == caretakerId);

            if (option == null)
            {
                return NotFound();
            }

            var menuItemId = option.CustomizationGroup!.MenuItemId;

            _context.CustomizationOptions.Remove(option);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Manage), new { menuItemId });
        }
    }
}