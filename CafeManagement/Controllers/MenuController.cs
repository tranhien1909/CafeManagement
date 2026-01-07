using CafeManagement.Data;
using CafeManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Controllers
{
    public class MenuController : Controller
    {
        private readonly CafeDbContext _context;

        public MenuController(CafeDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var menuItems = _context.MenuItems
                .Include(m => m.Category)
                .OrderBy(m => m.Category!.DisplayOrder)
                .ThenBy(m => m.Name)
                .ToList();

            ViewBag.Categories = _context.Categories.Where(c => c.IsActive).ToList();
            return View(menuItems);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            ViewBag.Categories = new SelectList(_context.Categories.Where(c => c.IsActive), "Id", "Name");
            ViewBag.Types = new SelectList(new[] { "Food", "Drink", "Dessert", "Snack" });
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(MenuItem menuItem)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                menuItem.CreatedAt = DateTime.Now;
                _context.MenuItems.Add(menuItem);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Menu item added successfully!";
                return RedirectToAction("Index");
            }

            ViewBag.Categories = new SelectList(_context.Categories.Where(c => c.IsActive), "Id", "Name", menuItem.CategoryId);
            ViewBag.Types = new SelectList(new[] { "Food", "Drink", "Dessert", "Snack" }, menuItem.Type);
            return View(menuItem);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var menuItem = _context.MenuItems.Find(id);
            if (menuItem == null) return NotFound();

            ViewBag.Categories = new SelectList(_context.Categories.Where(c => c.IsActive), "Id", "Name", menuItem.CategoryId);
            ViewBag.Types = new SelectList(new[] { "Food", "Drink", "Dessert", "Snack" }, menuItem.Type);
            return View(menuItem);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(MenuItem menuItem)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                _context.Update(menuItem);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Menu item updated successfully!";
                return RedirectToAction("Index");
            }

            ViewBag.Categories = new SelectList(_context.Categories.Where(c => c.IsActive), "Id", "Name", menuItem.CategoryId);
            ViewBag.Types = new SelectList(new[] { "Food", "Drink", "Dessert", "Snack" }, menuItem.Type);
            return View(menuItem);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var menuItem = _context.MenuItems.Find(id);
            if (menuItem == null) return NotFound();

            _context.MenuItems.Remove(menuItem);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Menu item deleted successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ToggleAvailability(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var menuItem = _context.MenuItems.Find(id);
            if (menuItem == null) return NotFound();

            menuItem.IsAvailable = !menuItem.IsAvailable;
            _context.SaveChanges();
            TempData["SuccessMessage"] = $"Menu item {(menuItem.IsAvailable ? "activated" : "deactivated")} successfully!";
            return RedirectToAction("Index");
        }

        // Categories management
        public IActionResult Categories()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var categories = _context.Categories.OrderBy(c => c.DisplayOrder).ToList();
            return View(categories);
        }

        [HttpPost]
        public IActionResult CreateCategory(Category category)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                category.CreatedAt = DateTime.Now;
                _context.Categories.Add(category);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Category added successfully!";
            }
            return RedirectToAction("Categories");
        }

        [HttpPost]
        public IActionResult DeleteCategory(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var category = _context.Categories.Find(id);
            if (category == null) return NotFound();

            _context.Categories.Remove(category);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Category deleted successfully!";
            return RedirectToAction("Categories");
        }

        private bool IsLoggedIn()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("UserId"));
        }
    }
}

