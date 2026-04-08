using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BangkokSweetheart.Data;
using BangkokSweetheart.Models;

namespace BangkokSweetheart.Pages
{
    /// <summary>
    /// Home page model — displays a hero section and featured sweets.
    /// Queries the database for the 3 most recently added available items
    /// and loads editable text content from the SiteContents table.
    /// </summary>
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // Property to hold featured sweets for the view
        public List<Sweet> FeaturedSweets { get; set; } = new();

        // Counts for the stats display
        public int TotalSweets { get; set; }
        public int CookieCount { get; set; }
        public int SweetRollCount { get; set; }
        public int CustardBunCount { get; set; }

        // Editable page content keyed by SectionKey
        public Dictionary<string, string> PageContent { get; set; } = new();

        public async Task OnGetAsync()
        {
            // Get 3 newest available sweets for the featured section
            FeaturedSweets = await _context.Sweets
                .Where(s => s.IsAvailable)
                .OrderByDescending(s => s.CreatedAt)
                .Take(3)
                .ToListAsync();

            // Count sweets by category for the stats section
            TotalSweets = await _context.Sweets.CountAsync();
            CookieCount = await _context.Sweets.CountAsync(s => s.Category == SweetCategory.Cookie);
            SweetRollCount = await _context.Sweets.CountAsync(s => s.Category == SweetCategory.SweetRoll);
            CustardBunCount = await _context.Sweets.CountAsync(s => s.Category == SweetCategory.CustardBun);

            // Load editable text content for the Home page
            PageContent = await _context.SiteContents
                .Where(sc => sc.PageKey == "Home")
                .ToDictionaryAsync(sc => sc.SectionKey, sc => sc.Content);
        }

        /// <summary>
        /// Helper to get content by section key with a fallback default.
        /// </summary>
        public string GetContent(string sectionKey, string fallback = "")
        {
            return PageContent.TryGetValue(sectionKey, out var value) ? value : fallback;
        }
    }
}
