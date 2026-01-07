using CafeManagement.Data;
using CafeManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Controllers
{
    public class ReservationsController : Controller
    {
        private readonly CafeDbContext _context;

        public ReservationsController(CafeDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var reservations = _context.Reservations
                .Include(r => r.Table)
                .OrderByDescending(r => r.ReservationDate)
                .ThenByDescending(r => r.ReservationTime)
                .ToList();

            return View(reservations);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            ViewBag.Tables = _context.Tables.Where(t => t.Status == "Available" || t.Status == "Reserved").ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Reservation reservation)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                reservation.Status = "Pending";
                reservation.CreatedAt = DateTime.Now;

                var table = _context.Tables.Find(reservation.TableId);
                if (table != null)
                {
                    table.Status = "Reserved";
                    table.ReservedUntil = reservation.ReservationDate.Date.Add(reservation.ReservationTime).AddHours(2);
                }

                _context.Reservations.Add(reservation);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Reservation created successfully!";
                return RedirectToAction("Index");
            }

            ViewBag.Tables = _context.Tables.Where(t => t.Status == "Available" || t.Status == "Reserved").ToList();
            return View(reservation);
        }

        [HttpPost]
        public IActionResult UpdateStatus(int id, string status)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var reservation = _context.Reservations.Find(id);
            if (reservation == null) return NotFound();

            reservation.Status = status;
            if (status == "Cancelled" || status == "Completed")
            {
                var table = _context.Tables.Find(reservation.TableId);
                if (table != null)
                {
                    table.Status = "Available";
                    table.ReservedUntil = null;
                }
            }

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Reservation status updated successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var reservation = _context.Reservations.Find(id);
            if (reservation == null) return NotFound();

            var table = _context.Tables.Find(reservation.TableId);
            if (table != null)
            {
                table.Status = "Available";
                table.ReservedUntil = null;
            }

            _context.Reservations.Remove(reservation);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Reservation deleted successfully!";
            return RedirectToAction("Index");
        }

        private bool IsLoggedIn()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("UserId"));
        }
    }
}

