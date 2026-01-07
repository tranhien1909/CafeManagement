using CafeManagement.Data;
using CafeManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Controllers
{
    public class InventoryController : Controller
    {
        private readonly CafeDbContext _context;

        public InventoryController(CafeDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string search, string category)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var inventory = _context.Inventories.AsQueryable();

            // Search by name
            if (!string.IsNullOrEmpty(search))
            {
                inventory = inventory.Where(i => i.ItemName.Contains(search));
            }

            // Filter by category
            if (!string.IsNullOrEmpty(category))
            {
                inventory = inventory.Where(i => i.Category == category);
            }

            var inventoryList = inventory
                .OrderBy(i => i.Category)
                .ThenBy(i => i.ItemName)
                .ToList();

            // Statistics
            ViewBag.TotalItems = inventoryList.Count;
            ViewBag.TotalValue = inventoryList.Sum(i => i.TotalValue);
            ViewBag.LowStockCount = inventoryList.Count(i => i.Quantity <= i.MinimumStock);
            ViewBag.OutOfStockCount = inventoryList.Count(i => i.Quantity == 0);
            ViewBag.LowStock = inventoryList.Where(i => i.Quantity <= i.MinimumStock).ToList();
            ViewBag.Categories = _context.Inventories.Select(i => i.Category).Distinct().ToList();
            ViewBag.SearchTerm = search;
            ViewBag.SelectedCategory = category;

            return View(inventoryList);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Inventory inventory)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                inventory.TotalValue = inventory.Quantity * inventory.UnitPrice;
                inventory.CreatedAt = DateTime.Now;
                inventory.LastRestocked = DateTime.Now;
                _context.Inventories.Add(inventory);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Inventory item added successfully!";
                return RedirectToAction("Index");
            }
            return View(inventory);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var inventory = _context.Inventories.Find(id);
            if (inventory == null) return NotFound();
            return View(inventory);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Inventory inventory)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                inventory.TotalValue = inventory.Quantity * inventory.UnitPrice;
                _context.Update(inventory);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Inventory item updated successfully!";
                return RedirectToAction("Index");
            }
            return View(inventory);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var inventory = _context.Inventories.Find(id);
            if (inventory == null) return NotFound();

            _context.Inventories.Remove(inventory);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Inventory item deleted successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Restock(int id, int quantity, decimal? newUnitPrice)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var inventory = _context.Inventories.Find(id);
            if (inventory == null) return NotFound();

            // If new price provided, update price
            if (newUnitPrice.HasValue && newUnitPrice.Value > 0)
            {
                inventory.UnitPrice = newUnitPrice.Value;
            }

            inventory.Quantity += quantity;
            inventory.TotalValue = inventory.Quantity * inventory.UnitPrice;
            inventory.LastRestocked = DateTime.Now;
            _context.SaveChanges();
            TempData["SuccessMessage"] = $"Restocked {quantity} {inventory.Unit} of {inventory.ItemName} successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult AdjustStock(int id, int quantity, string reason)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var inventory = _context.Inventories.Find(id);
            if (inventory == null) return NotFound();

            // Check quantity after adjustment
            var newQuantity = inventory.Quantity + quantity;
            if (newQuantity < 0)
            {
                TempData["ErrorMessage"] = "Quantity cannot be negative!";
                return RedirectToAction("Index");
            }

            inventory.Quantity = newQuantity;
            inventory.TotalValue = inventory.Quantity * inventory.UnitPrice;
            _context.SaveChanges();
            TempData["SuccessMessage"] = $"Stock adjusted for {inventory.ItemName} successfully!";
            return RedirectToAction("Index");
        }

        private bool IsLoggedIn()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("UserId"));
        }
    }
}

