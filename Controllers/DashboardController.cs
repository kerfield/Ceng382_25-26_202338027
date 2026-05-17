using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareBite.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            if (User.IsInRole("Admin"))
            {
                return RedirectToAction("Logs", "Admin");
            }

            if (User.IsInRole("Caretaker"))
            {
                return RedirectToAction("Index", "MenuItems");
            }

            if (User.IsInRole("User"))
            {
                return RedirectToAction("Index", "UserMenus");
            }

            return RedirectToAction("Index", "Home");
        }
    }
}