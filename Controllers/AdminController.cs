using CareBite.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CareBite.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 10;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Logs(string? searchTerm, int page = 1)
        {
            if (page < 1)
            {
                page = 1;
            }

            var query = _context.SystemLogs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(l =>
                    l.UserEmail!.Contains(searchTerm) ||
                    l.UserRole!.Contains(searchTerm) ||
                    l.Action.Contains(searchTerm) ||
                    l.Description.Contains(searchTerm) ||
                    l.IpAddress!.Contains(searchTerm));
            }

            var totalItems = await query.CountAsync();

            var logs = await query
                .OrderByDescending(l => l.CreatedAt)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            ViewBag.SearchTerm = searchTerm;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)PageSize);

            return View(logs);
        }

        public async Task<IActionResult> EmailLogs(string? searchTerm, int page = 1)
        {
            if (page < 1)
            {
                page = 1;
            }

            var query = _context.EmailLogs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(e =>
                    e.RecipientEmail.Contains(searchTerm) ||
                    e.EmailType.Contains(searchTerm) ||
                    e.Subject.Contains(searchTerm) ||
                    e.Body.Contains(searchTerm));
            }

            var totalItems = await query.CountAsync();

            var emails = await query
                .OrderByDescending(e => e.CreatedAt)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            ViewBag.SearchTerm = searchTerm;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)PageSize);

            return View(emails);
        }
    }
}