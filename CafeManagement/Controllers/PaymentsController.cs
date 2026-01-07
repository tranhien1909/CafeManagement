using CafeManagement.Data;
using CafeManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Controllers
{
    public class PaymentsController : Controller
    {
        private readonly CafeDbContext _context;

        public PaymentsController(CafeDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var payments = _context.Payments
                .Include(p => p.Order)
                    .ThenInclude(o => o!.Table)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

            return View(payments);
        }

        [HttpGet]
        public IActionResult Create(int orderId)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var order = _context.Orders
                .Include(o => o.Table)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .FirstOrDefault(o => o.Id == orderId);

            if (order == null) return NotFound();

            var payment = new Payment
            {
                OrderId = orderId,
                Amount = order.Total,
                PaymentMethod = "Cash"
            };

            ViewBag.Order = order;
            return View(payment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Payment payment)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            // These fields are set on server
            ModelState.Remove(nameof(Payment.Status));
            ModelState.Remove(nameof(Payment.CreatedAt));
            ModelState.Remove(nameof(Payment.Notes)); // Notes is optional, not required

            // Don't depend on ModelState, only check minimum conditions
            if (payment.OrderId > 0 && payment.Amount > 0)
            {
                try
                {
                    var order = _context.Orders
                        .Include(o => o.OrderItems)
                        .FirstOrDefault(o => o.Id == payment.OrderId);
                    
                    if (order == null)
                    {
                        ModelState.AddModelError("", "Order not found");
                    }
                    else
                    {
                        payment.Status = "Completed";
                        payment.CreatedAt = DateTime.Now;
                        // Ensure Notes is not null if empty
                        if (string.IsNullOrWhiteSpace(payment.Notes))
                        {
                            payment.Notes = string.Empty;
                        }

                        order.Status = "Completed";
                        order.CompletedAt = DateTime.Now;

                        var table = _context.Tables.Find(order.TableId);
                        if (table != null)
                        {
                            table.Status = "Available";
                        }

                        _context.Payments.Add(payment);
                        _context.SaveChanges();
                        
                        TempData["SuccessMessage"] = "Payment completed successfully! Table has been returned to available status.";
                        return RedirectToAction("Index", "Tables");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error processing payment: {ex.Message}");
                }
            }

            var orderForView = _context.Orders
                .Include(o => o.Table)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .FirstOrDefault(o => o.Id == payment.OrderId);

            ViewBag.Order = orderForView;
            return View(payment);
        }

        [HttpPost]
        public IActionResult Refund(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var payment = _context.Payments.Find(id);
            if (payment == null) return NotFound();

            payment.Status = "Refunded";
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Refund processed successfully!";
            return RedirectToAction("Index");
        }

        private bool IsLoggedIn()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("UserId"));
        }
    }
}

