using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BangkokSweetheart.Data;
using BangkokSweetheart.Models;

namespace BangkokSweetheart.Pages
{
    /// <summary>
    /// Public page for customers to look up their orders by email.
    /// No login required — matches the public ordering pattern.
    /// </summary>
    public class TrackOrderModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public TrackOrderModel(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Email to search for. Supports GET binding so URLs are shareable.
        /// </summary>
        [BindProperty(SupportsGet = true)]
        public string? Email { get; set; }

        /// <summary>
        /// Optional order ID filter.
        /// </summary>
        [BindProperty(SupportsGet = true)]
        public int? OrderId { get; set; }

        /// <summary>
        /// Orders matching the search criteria.
        /// </summary>
        public List<Order> FoundOrders { get; set; } = new();

        /// <summary>
        /// Whether a search has been performed (to distinguish "no results" from "no search").
        /// </summary>
        public bool HasSearched { get; set; }

        public async Task OnGetAsync()
        {
            if (!string.IsNullOrWhiteSpace(Email))
            {
                HasSearched = true;

                var query = _context.Orders
                    .Include(o => o.Items)
                        .ThenInclude(oi => oi.Sweet)
                    .Include(o => o.Event)
                    .Where(o => o.Email.ToLower() == Email.Trim().ToLower());

                if (OrderId.HasValue)
                {
                    query = query.Where(o => o.Id == OrderId.Value);
                }

                FoundOrders = await query
                    .OrderByDescending(o => o.OrderDate)
                    .ToListAsync();
            }
        }
    }
}
