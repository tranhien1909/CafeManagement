using CafeManagement.Data;
using Microsoft.AspNetCore.Mvc;

namespace CafeManagement.Controllers
{
    public class SettingsController : Controller
    {
        private readonly CafeDbContext _context;

        public SettingsController(CafeDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            ViewBag.Username = HttpContext.Session.GetString("Username");
            ViewBag.FullName = HttpContext.Session.GetString("FullName");
            ViewBag.Email = HttpContext.Session.GetString("Email");
            ViewBag.Role = HttpContext.Session.GetString("Role");

            return View();
        }

        [HttpPost]
        public IActionResult UpdateTheme(string theme)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            HttpContext.Session.SetString("Theme", theme);
            return Json(new { success = true });
        }

        private bool IsLoggedIn()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("UserId"));
        }
    }
}



