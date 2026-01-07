using CafeManagement.Data;
using CafeManagement.Models;
using CafeManagement.Models.ViewModels;
using CafeManagement.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Controllers
{
    public class AccountController : Controller
    {
        private readonly AuthService _authService;
        private readonly CafeDbContext _context;

        public AccountController(AuthService authService, CafeDbContext context)
        {
            _authService = authService;
            _context = context;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (IsLoggedIn())
            {
                return RedirectToAction("Index", "Dashboard");
            }
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = _authService.Authenticate(model.Username, model.Password);
            if (user == null)
            {
                ModelState.AddModelError("", "Invalid username or password");
                return View(model);
            }

            // Set session
            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Role", user.Role);
            HttpContext.Session.SetString("FullName", user.FullName);

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectToAction("Index", "Dashboard");
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (IsLoggedIn())
            {
                return RedirectToAction("Index", "Dashboard");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (_authService.UsernameExists(model.Username))
            {
                ModelState.AddModelError("Username", "Username already exists");
                return View(model);
            }

            if (_authService.EmailExists(model.Email))
            {
                ModelState.AddModelError("Email", "Email already in use");
                return View(model);
            }

            // Check if user is admin (for creating account)
            if (!IsAdmin())
            {
                // Store registration request in session and redirect to admin login
                HttpContext.Session.SetString("PendingRegistration", System.Text.Json.JsonSerializer.Serialize(model));
                TempData["Message"] = "Please login with Admin account to create a new account";
                return RedirectToAction("AdminLogin", new { returnUrl = Url.Action("CreateAccount", "Account") });
            }

            // Admin is logged in, create the account
            var user = new User
            {
                Username = model.Username,
                Email = model.Email,
                PasswordHash = model.Password, // Will be hashed in service
                Role = model.Role,
                FullName = model.FullName,
                Phone = model.Phone,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            if (_authService.CreateUser(user))
            {
                TempData["SuccessMessage"] = "Account created successfully! Please login.";
                return RedirectToAction("Login");
            }

            ModelState.AddModelError("", "An error occurred while creating the account");
            return View(model);
        }

        [HttpGet]
        public IActionResult AdminLogin(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdminLogin(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = _authService.Authenticate(model.Username, model.Password);
            if (user == null || user.Role != "Admin")
            {
                ModelState.AddModelError("", "Only administrators have access");
                return View(model);
            }

            // Set session
            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Role", user.Role);
            HttpContext.Session.SetString("FullName", user.FullName);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            // Check if there's a pending registration
            var pendingReg = HttpContext.Session.GetString("PendingRegistration");
            if (!string.IsNullOrEmpty(pendingReg))
            {
                HttpContext.Session.Remove("PendingRegistration");
                TempData["PendingRegistration"] = pendingReg;
                return RedirectToAction("CreateAccount");
            }

            return RedirectToAction("Index", "Dashboard");
        }

        [HttpGet]
        public IActionResult CreateAccount()
        {
            if (!IsAdmin())
            {
                TempData["ErrorMessage"] = "Only administrators can create accounts";
                return RedirectToAction("Login");
            }

            RegisterViewModel model = new RegisterViewModel();
            
            // Check if there's a pending registration from TempData
            var pendingReg = TempData["PendingRegistration"] as string;
            if (!string.IsNullOrEmpty(pendingReg))
            {
                model = System.Text.Json.JsonSerializer.Deserialize<RegisterViewModel>(pendingReg) ?? new RegisterViewModel();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateAccount(RegisterViewModel model)
        {
            if (!IsAdmin())
            {
                TempData["ErrorMessage"] = "Only administrators can create accounts";
                return RedirectToAction("Login");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (_authService.UsernameExists(model.Username))
            {
                ModelState.AddModelError("Username", "Username already exists");
                return View(model);
            }

            if (_authService.EmailExists(model.Email))
            {
                ModelState.AddModelError("Email", "Email already in use");
                return View(model);
            }

            var user = new User
            {
                Username = model.Username,
                Email = model.Email,
                PasswordHash = model.Password,
                Role = model.Role,
                FullName = model.FullName,
                Phone = model.Phone,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            if (_authService.CreateUser(user))
            {
                TempData["SuccessMessage"] = "Account created successfully!";
                return RedirectToAction("Index", "Dashboard");
            }

            ModelState.AddModelError("", "An error occurred while creating the account");
            return View(model);
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = _authService.GetUserByUsernameOrEmail(model.UsernameOrEmail);
            if (user == null)
            {
                ModelState.AddModelError("", "Account not found with the provided information");
                return View(model);
            }

            // Simple password reset - in production, send email
            // For demo, we'll just show a message
            TempData["InfoMessage"] = $"Default password for account '{user.Username}' is 'password123'. Please change your password after logging in.";
            
            // Reset password to default (for demo only)
            user.PasswordHash = AuthService.HashPassword("password123");
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // Helper methods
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

