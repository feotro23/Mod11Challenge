using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BangkokSweetheart.Data;
using BangkokSweetheart.Models;

namespace BangkokSweetheart.Pages.Sweets
{
    /// <summary>
    /// Admin dashboard — lists all sweets in a table with links to
    /// Create, Edit, and Delete operations (full CRUD).
    /// Protected by the "AdminPolicy" authorization policy set in Program.cs.
    /// </summary>
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // All sweets loaded from the database
        public List<Sweet> Sweets { get; set; } = new();

        // Count of pending orders for the dashboard
        public int PendingOrderCount { get; set; }

        public async Task OnGetAsync()
        {
            // Load all sweets ordered by category then name
            Sweets = await _context.Sweets
                .OrderBy(s => s.Category)
                .ThenBy(s => s.Name)
                .ToListAsync();

            // Count pending orders for the status indicator
            PendingOrderCount = await _context.Orders
                .CountAsync(o => o.Status == OrderStatus.Pending);
        }
    }
}
