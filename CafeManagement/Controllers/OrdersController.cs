using CafeManagement.Data;
using CafeManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Controllers
{
    public class OrdersController : Controller
    {
        private readonly CafeDbContext _context;

        public OrdersController(CafeDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var orders = _context.Orders
                .Include(o => o.Table)
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            return View(orders);
        }

        [HttpGet]
        public IActionResult Create(int? tableId)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            ViewBag.Tables = _context.Tables.Where(t => t.Status == "Available" || t.Status == "Occupied").ToList();
            ViewBag.MenuItems = _context.MenuItems.Where(m => m.IsAvailable).Include(m => m.Category).ToList();

            var order = new Order();
            if (tableId.HasValue)
            {
                order.TableId = tableId.Value;
            }

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Order order, List<int> menuItemIds, List<int> quantities)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            // These fields are generated on server, no need to validate from form
            ModelState.Remove(nameof(Order.OrderNumber));
            ModelState.Remove(nameof(Order.Status));
            ModelState.Remove(nameof(Order.SubTotal));
            ModelState.Remove(nameof(Order.Tax));
            ModelState.Remove(nameof(Order.Total));
            ModelState.Remove(nameof(Order.CreatedAt));
            ModelState.Remove(nameof(Order.CompletedAt));
            ModelState.Remove(nameof(Order.UserId));
            ModelState.Remove(nameof(Order.OrderItems));
            ModelState.Remove(nameof(Order.Notes)); // Notes is optional, not required

            // Check if table is selected
            if (order.TableId == 0)
            {
                ModelState.AddModelError("TableId", "Please select a table");
            }

            // Check if at least one item is selected
            if (menuItemIds == null || menuItemIds.Count == 0)
            {
                ModelState.AddModelError("", "Please select at least one item");
            }

            // Don't depend on ModelState, only use simple business conditions
            if (menuItemIds != null && menuItemIds.Count > 0 && order.TableId > 0)
            {
                try
                {
                    // Step 1: Create Order first (without OrderItems)
                    order.OrderNumber = $"ORD{DateTime.Now:yyyyMMddHHmmss}";
                    order.UserId = int.Parse(HttpContext.Session.GetString("UserId")!);
                    order.Status = "Pending";
                    order.CreatedAt = DateTime.Now;
                    order.SubTotal = 0;
                    order.Tax = 0;
                    order.Total = 0;
                    // Ensure Notes is not null if empty
                    if (string.IsNullOrWhiteSpace(order.Notes))
                    {
                        order.Notes = string.Empty;
                    }

                    // Save Order to get Id
                    _context.Orders.Add(order);
                    _context.SaveChanges();

                    // Step 2: Calculate and create OrderItems with existing OrderId
                    decimal subtotal = 0;
                    var orderItems = new List<OrderItem>();

                    for (int i = 0; i < menuItemIds.Count; i++)
                    {
                        var menuItem = _context.MenuItems.Find(menuItemIds[i]);
                        if (menuItem != null)
                        {
                            var quantity = quantities != null && i < quantities.Count && quantities[i] > 0 ? quantities[i] : 1;
                            var unitPrice = menuItem.Price;
                            var totalPrice = unitPrice * quantity;

                            orderItems.Add(new OrderItem
                            {
                                OrderId = order.Id, // Set OrderId after Order has Id
                                MenuItemId = menuItemIds[i],
                                Quantity = quantity,
                                UnitPrice = unitPrice,
                                TotalPrice = totalPrice,
                                Status = "Pending"
                            });

                            subtotal += totalPrice;
                        }
                    }

                    // Step 3: Add OrderItems to context
                    if (orderItems.Count > 0)
                    {
                        _context.OrderItems.AddRange(orderItems);
                    }

                    // Step 4: Update total amount for Order
                    order.SubTotal = subtotal;
                    order.Tax = subtotal * 0.1m; // 10% tax
                    order.Total = order.SubTotal + order.Tax - (order.Discount > 0 ? order.Discount : 0);

                    // Step 5: Update table status to occupied
                    var table = _context.Tables.Find(order.TableId);
                    if (table != null)
                    {
                        table.Status = "Occupied";
                    }

                    // Step 6: Save all changes
                    _context.SaveChanges();

                    TempData["SuccessMessage"] = "Order created successfully!";
                    return RedirectToAction("Details", new { id = order.Id });
                }
                catch (Exception ex)
                {
                    // If error, delete created Order (if any) to avoid orphan record
                    if (order.Id > 0)
                    {
                        try
                        {
                            var orderToDelete = _context.Orders.Find(order.Id);
                            if (orderToDelete != null)
                            {
                                _context.Orders.Remove(orderToDelete);
                                _context.SaveChanges();
                            }
                        }
                        catch { }
                    }

                    ModelState.AddModelError("", $"Error creating order: {ex.Message}");
                    if (ex.InnerException != null)
                    {
                        ModelState.AddModelError("", $"Error details: {ex.InnerException.Message}");
                    }
                }
            }

            ViewBag.Tables = _context.Tables.Where(t => t.Status == "Available" || t.Status == "Occupied").ToList();
            ViewBag.MenuItems = _context.MenuItems.Where(m => m.IsAvailable).Include(m => m.Category).ToList();
            return View(order);
        }

        public IActionResult Details(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var order = _context.Orders
                .Include(o => o.Table)
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                        .ThenInclude(mi => mi!.Category)
                .FirstOrDefault(o => o.Id == id);

            if (order == null) return NotFound();

            return View(order);
        }

        [HttpPost]
        public IActionResult UpdateStatus(int id, string status)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var order = _context.Orders.Find(id);
            if (order == null) return NotFound();

            order.Status = status;
            if (status == "Completed")
            {
                order.CompletedAt = DateTime.Now;
                var table = _context.Tables.Find(order.TableId);
                if (table != null)
                {
                    table.Status = "Available";
                }
            }

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Order status updated successfully!";
            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        public IActionResult Cancel(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var order = _context.Orders.Find(id);
            if (order == null) return NotFound();

            order.Status = "Cancelled";
            var table = _context.Tables.Find(order.TableId);
            if (table != null)
            {
                table.Status = "Available";
            }

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Order cancelled successfully!";
            return RedirectToAction("Index");
        }

        private bool IsLoggedIn()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("UserId"));
        }
    }
}

