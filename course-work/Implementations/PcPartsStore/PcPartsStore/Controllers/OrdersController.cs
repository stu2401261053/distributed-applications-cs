using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PcPartsStore.Data;
using PcPartsStore.Models;
using System.Security.Claims;

namespace PcPartsStore.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        public async Task<IActionResult> Index(string sortOrder, string searchCustomer, string searchStatus, int? pageNumber)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["TotalSortParm"] = String.IsNullOrEmpty(sortOrder) ? "total_desc" : "";
            ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";
            ViewData["SearchCustomer"] = searchCustomer;
            ViewData["SearchStatus"] = searchStatus;

            var orders = _context.Orders.Include(o => o.Component).AsQueryable();

            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                if (!String.IsNullOrEmpty(searchCustomer))
                {
                    orders = orders.Where(o => o.CustomerName.Contains(searchCustomer));
                }

                if (!String.IsNullOrEmpty(searchStatus))
                {
                    orders = orders.Where(o => o.Status.Contains(searchStatus));
                }

                orders = sortOrder switch
                {
                    "total_desc" => orders.OrderByDescending(o => o.TotalPrice),
                    "Date" => orders.OrderBy(o => o.OrderDate),
                    "date_desc" => orders.OrderByDescending(o => o.OrderDate),
                    _ => orders.OrderBy(o => o.TotalPrice),
                };
            }
            else
            {
                orders = orders.OrderByDescending(o => o.OrderDate);
            }

            int pageSize = 5;
            return View(await PaginatedList<Order>.CreateAsync(orders.AsNoTracking(), pageNumber ?? 1, pageSize));
        }

        
        [Authorize]
        public IActionResult Create(int? componentId)
        {
            ViewData["ComponentId"] = new SelectList(_context.Components, "Id", "Name", componentId);
            return View();
        }

        // POST: Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create([Bind("ComponentId,CustomerName,ShippingAddress,Quantity")] Order order)
        {
            ModelState.Remove("Component");
            ModelState.Remove("UserId");
            ModelState.Remove("Status");

            var component = await _context.Components.FindAsync(order.ComponentId);
            if (component == null)
            {
                ModelState.AddModelError("ComponentId", "Избраният компонент не съществува.");
            }

            if (ModelState.IsValid && component != null)
            {
                order.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
                order.OrderDate = DateTime.Now;
                order.Status = "Обработва се";
                order.TotalPrice = component.Price * order.Quantity;

                _context.Add(order);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["ComponentId"] = new SelectList(_context.Components, "Id", "Name", order.ComponentId);
            return View(order);
        }

       
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            ViewData["ComponentId"] = new SelectList(_context.Components, "Id", "Name", order.ComponentId);
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ComponentId,CustomerName,ShippingAddress,Quantity,TotalPrice,OrderDate,Status,UserId")] Order order)
        {
            if (id != order.Id) return NotFound();

            ModelState.Remove("Component");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Orders.Any(e => e.Id == order.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ComponentId"] = new SelectList(_context.Components, "Id", "Name", order.ComponentId);
            return View(order);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.Orders
                .Include(o => o.Component)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (order == null) return NotFound();

            return View(order);
        }

      
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}