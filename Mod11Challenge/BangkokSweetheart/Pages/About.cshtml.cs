using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BangkokSweetheart.Data;

namespace BangkokSweetheart.Pages
{
    /// <summary>
    /// About page — loads editable content from the SiteContents table.
    /// </summary>
    public class AboutModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public AboutModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // Editable page content keyed by SectionKey
        public Dictionary<string, string> PageContent { get; set; } = new();

        public async Task OnGetAsync()
        {
            PageContent = await _context.SiteContents
                .Where(sc => sc.PageKey == "About")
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
