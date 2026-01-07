using CafeManagement.Data;
using CafeManagement.Models;
using CafeManagement.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Controllers
{
    public class TablesController : Controller
    {
        private readonly CafeDbContext _context;

        public TablesController(CafeDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var tables = _context.Tables
                .OrderBy(t => t.Status == "Available" ? 0 :
                              t.Status == "Reserved" ? 1 :
                              t.Status == "Occupied" ? 2 : 3)
                .ThenBy(t => t.TableNumber)
                .Select(t => new TableStatusViewModel
                {
                    Id = t.Id,
                    TableNumber = t.TableNumber,
                    Status = t.Status,
                    Capacity = t.Capacity,
                    Location = t.Location,
                    ActiveOrderId = t.Orders
                        .Where(o => o.Status != "Completed" && o.Status != "Cancelled")
                        .OrderByDescending(o => o.CreatedAt)
                        .Select(o => (int?)o.Id)
                        .FirstOrDefault(),
                    ActiveOrderNumber = t.Orders
                        .Where(o => o.Status != "Completed" && o.Status != "Cancelled")
                        .OrderByDescending(o => o.CreatedAt)
                        .Select(o => o.OrderNumber)
                        .FirstOrDefault(),
                    ActiveOrderTotal = t.Orders
                        .Where(o => o.Status != "Completed" && o.Status != "Cancelled")
                        .OrderByDescending(o => o.CreatedAt)
                        .Select(o => (decimal?)o.Total)
                        .FirstOrDefault()
                })
                .ToList();

            return View(tables);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Table table)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                table.CreatedAt = DateTime.Now;
                _context.Tables.Add(table);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Table added successfully!";
                return RedirectToAction("Index");
            }
            return View(table);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var table = _context.Tables.Find(id);
            if (table == null) return NotFound();
            return View(table);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Table table)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                _context.Update(table);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Table updated successfully!";
                return RedirectToAction("Index");
            }
            return View(table);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var table = _context.Tables.Find(id);
            if (table == null) return NotFound();

            _context.Tables.Remove(table);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Table deleted successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateStatus(int id, string status)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var table = _context.Tables.Find(id);
            if (table == null) return NotFound();

            table.Status = status;
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Table status updated successfully!";
            return RedirectToAction("Index");
        }

        private bool IsLoggedIn()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("UserId"));
        }
    }
}

