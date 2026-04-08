using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BangkokSweetheart.Data;
using BangkokSweetheart.Models;

namespace BangkokSweetheart.Pages.Admin
{
    /// <summary>
    /// Admin page for viewing and managing submitted customer orders.
    /// Allows updating order status (confirm, mark ready, complete, cancel)
    /// and deleting orders.
    /// </summary>
    public class ManageOrdersModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ManageOrdersModel(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// All orders loaded with their line items and sweet details.
        /// </summary>
        public List<Order> Orders { get; set; } = new();

        public async Task OnGetAsync()
        {
            Orders = await _context.Orders
                .Include(o => o.Items)
                    .ThenInclude(oi => oi.Sweet)
                .Include(o => o.Event)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        /// <summary>
        /// POST: Update the status of an order.
        /// Restores stock when an order is cancelled.
        /// </summary>
        public async Task<IActionResult> OnPostUpdateStatusAsync(int id, OrderStatus status)
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            // Restore stock when cancelling a non-cancelled order
            if (status == OrderStatus.Cancelled && order.Status != OrderStatus.Cancelled)
            {
                foreach (var item in order.Items)
                {
                    var sweet = await _context.Sweets.FindAsync(item.SweetId);
                    if (sweet != null)
                    {
                        sweet.StockQuantity += item.Quantity;
                    }
                }
            }

            order.Status = status;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Order #{order.Id} status updated to {status}.";
            return RedirectToPage();
        }

        /// <summary>
        /// POST: Confirm payment was received via Venmo.
        /// </summary>
        public async Task<IActionResult> OnPostConfirmPaymentAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            order.PaymentConfirmed = true;
            order.Status = OrderStatus.Confirmed;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Payment confirmed for Order #{order.Id}.";
            return RedirectToPage();
        }

        /// <summary>
        /// POST: Delete an order and its items.
        /// Restores stock unless the order was already cancelled.
        /// </summary>
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            // Restore stock if order wasn't already cancelled
            if (order.Status != OrderStatus.Cancelled)
            {
                foreach (var item in order.Items)
                {
                    var sweet = await _context.Sweets.FindAsync(item.SweetId);
                    if (sweet != null)
                    {
                        sweet.StockQuantity += item.Quantity;
                    }
                }
            }

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Order #{id} for {order.CustomerName} has been deleted.";
            return RedirectToPage();
        }
    }
}
