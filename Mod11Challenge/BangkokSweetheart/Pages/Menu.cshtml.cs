using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BangkokSweetheart.Data;
using BangkokSweetheart.Models;

namespace BangkokSweetheart.Pages
{
    /// <summary>
    /// Menu page — displays all sweets with optional category and dietary filtering.
    /// </summary>
    public class MenuModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public MenuModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Sweet> Sweets { get; set; } = new();

        /// <summary>
        /// Category filter from query string (e.g., ?category=Cookie).
        /// </summary>
        [BindProperty(SupportsGet = true)]
        public string? Category { get; set; }

        /// <summary>
        /// Dietary tag filter from query string (e.g., ?diet=Vegan).
        /// </summary>
        [BindProperty(SupportsGet = true)]
        public string? Diet { get; set; }

        /// <summary>
        /// All unique dietary tags found across all sweets, for building the filter bar.
        /// </summary>
        public List<string> AllDietaryTags { get; set; } = new();

        public async Task OnGetAsync()
        {
            IQueryable<Sweet> query = _context.Sweets;

            // Apply category filter
            if (!string.IsNullOrEmpty(Category) &&
                Enum.TryParse<SweetCategory>(Category, true, out var parsedCategory))
            {
                query = query.Where(s => s.Category == parsedCategory);
            }

            // Load all sweets first (for dietary filter and tag collection)
            var allSweets = await query
                .OrderByDescending(s => s.IsAvailable)
                .ThenBy(s => s.Name)
                .ToListAsync();

            // Collect all unique dietary tags across all sweets
            AllDietaryTags = allSweets
                .Where(s => !string.IsNullOrEmpty(s.DietaryTags))
                .SelectMany(s => s.DietaryTags!.Split(',', StringSplitOptions.TrimEntries))
                .Distinct()
                .OrderBy(t => t)
                .ToList();

            // Apply dietary filter in memory (comma-separated tags)
            if (!string.IsNullOrEmpty(Diet))
            {
                allSweets = allSweets
                    .Where(s => !string.IsNullOrEmpty(s.DietaryTags) &&
                                s.DietaryTags.Split(',', StringSplitOptions.TrimEntries)
                                    .Contains(Diet, StringComparer.OrdinalIgnoreCase))
                    .ToList();
            }

            Sweets = allSweets;
        }
    }
}
