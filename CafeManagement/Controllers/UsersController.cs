using CafeManagement.Data;
using CafeManagement.Models;
using CafeManagement.Models.ViewModels;
using CafeManagement.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Controllers
{
    public class UsersController : Controller
    {
        private readonly CafeDbContext _context;
        private readonly AuthService _authService;

        public UsersController(CafeDbContext context, AuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        public IActionResult Index()
        {
            if (!IsLoggedIn() || !IsAdmin()) return RedirectToAction("Login", "Account");

            var users = _context.Users.OrderBy(u => u.CreatedAt).ToList();
            return View(users);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!IsLoggedIn() || !IsAdmin()) return RedirectToAction("Login", "Account");

            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(User user)
        {
            if (!IsLoggedIn() || !IsAdmin()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                var existingUser = _context.Users.Find(user.Id);
                if (existingUser == null) return NotFound();

                existingUser.FullName = user.FullName;
                existingUser.Email = user.Email;
                existingUser.Phone = user.Phone;
                existingUser.Role = user.Role;
                existingUser.IsActive = user.IsActive;

                _context.SaveChanges();
                TempData["SuccessMessage"] = "User updated successfully!";
                return RedirectToAction("Index");
            }
            return View(user);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (!IsLoggedIn() || !IsAdmin()) return RedirectToAction("Login", "Account");

            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            _context.Users.Remove(user);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "User deleted successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ToggleActive(int id)
        {
            if (!IsLoggedIn() || !IsAdmin()) return RedirectToAction("Login", "Account");

            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            user.IsActive = !user.IsActive;
            _context.SaveChanges();
            TempData["SuccessMessage"] = $"User {(user.IsActive ? "activated" : "deactivated")} successfully!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 6)
            {
                ModelState.AddModelError("", "New password must be at least 6 characters");
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ModelState.AddModelError("", "Password confirmation does not match");
                return View();
            }

            var userId = int.Parse(HttpContext.Session.GetString("UserId")!);
            var user = _context.Users.Find(userId);
            if (user == null) return NotFound();

            if (!AuthService.VerifyPassword(oldPassword, user.PasswordHash))
            {
                ModelState.AddModelError("", "Old password is incorrect");
                return View();
            }

            user.PasswordHash = AuthService.HashPassword(newPassword);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Password changed successfully!";
            return RedirectToAction("Index", "Dashboard");
        }

        private bool IsLoggedIn()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("UserId"));
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }
    }
}

