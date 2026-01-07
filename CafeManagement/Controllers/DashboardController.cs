using CafeManagement.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Controllers
{
    public class DashboardController : Controller
    {
        private readonly CafeDbContext _context;

        public DashboardController(CafeDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.Username = HttpContext.Session.GetString("Username");
            ViewBag.FullName = HttpContext.Session.GetString("FullName");
            ViewBag.Role = HttpContext.Session.GetString("Role");

            // Get statistics
            var today = DateTime.Today;
            var stats = new
            {
                TotalOrders = _context.Orders.Count(),
                TodayOrders = _context.Orders.Count(o => o.CreatedAt.Date == today),
                TotalRevenue = _context.Orders.Where(o => o.Status == "Completed").Sum(o => (decimal?)o.Total) ?? 0,
                TodayRevenue = _context.Orders.Where(o => o.Status == "Completed" && o.CreatedAt.Date == today).Sum(o => (decimal?)o.Total) ?? 0,
                AvailableTables = _context.Tables.Count(t => t.Status == "Available"),
                TotalTables = _context.Tables.Count(),
                TotalMenuItems = _context.MenuItems.Count(m => m.IsAvailable),
                PendingOrders = _context.Orders.Count(o => o.Status == "Pending" || o.Status == "Preparing")
            };

            ViewBag.Stats = stats;
            return View();
        }

        private bool IsLoggedIn()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("UserId"));
        }
    }
}



