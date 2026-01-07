using CafeManagement.Data;
using CafeManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Controllers
{
    public class ReportsController : Controller
    {
        private readonly CafeDbContext _context;

        public ReportsController(CafeDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var reports = _context.Reports
                .Include(r => r.CreatedByUser)
                .OrderByDescending(r => r.ReportDate)
                .ToList();

            return View(reports);
        }

        public IActionResult Sales()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var startDate = DateTime.Today.AddDays(-30);
            var orders = _context.Orders
                .Where(o => o.CreatedAt >= startDate && o.Status == "Completed")
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .ToList();

            ViewBag.StartDate = startDate;
            ViewBag.EndDate = DateTime.Now;
            ViewBag.Orders = orders;
            ViewBag.TotalRevenue = orders.Sum(o => o.Total);
            ViewBag.TotalOrders = orders.Count;

            return View();
        }

        [HttpPost]
        public IActionResult Sales(DateTime? startDate, DateTime? endDate)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            startDate ??= DateTime.Today.AddDays(-30);
            endDate ??= DateTime.Now;

            var orders = _context.Orders
                .Where(o => o.CreatedAt >= startDate && o.CreatedAt <= endDate && o.Status == "Completed")
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .ToList();

            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            ViewBag.Orders = orders;
            ViewBag.TotalRevenue = orders.Sum(o => o.Total);
            ViewBag.TotalOrders = orders.Count;

            return View();
        }

        public IActionResult Inventory()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var inventory = _context.Inventories
                .OrderBy(i => i.Category)
                .ThenBy(i => i.ItemName)
                .ToList();

            ViewBag.LowStock = inventory.Where(i => i.Quantity <= i.MinimumStock).ToList();
            return View(inventory);
        }

        public IActionResult Daily()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var today = DateTime.Today;
            var orders = _context.Orders
                .Where(o => o.CreatedAt.Date == today)
                .Include(o => o.Table)
                .Include(o => o.User)
                .ToList();

            ViewBag.Date = today;
            ViewBag.Orders = orders;
            ViewBag.TotalRevenue = orders.Where(o => o.Status == "Completed").Sum(o => o.Total);
            ViewBag.TotalOrders = orders.Count;

            return View();
        }

        private bool IsLoggedIn()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("UserId"));
        }
    }
}



