using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BangkokSweetheart.Data;
using BangkokSweetheart.Models;

namespace BangkokSweetheart.Pages.Admin
{
    /// <summary>
    /// Admin page for editing the About page text content.
    /// Loads all SiteContent rows with PageKey "About" and lets the admin update them.
    /// </summary>
    public class EditAboutModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditAboutModel(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// All editable content sections for the About page.
        /// </summary>
        [BindProperty]
        public List<SiteContent> Sections { get; set; } = new();

        public async Task OnGetAsync()
        {
            Sections = await _context.SiteContents
                .Where(sc => sc.PageKey == "About")
                .OrderBy(sc => sc.Id)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Validate each section's content
            for (int i = 0; i < Sections.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(Sections[i].Content))
                {
                    ModelState.AddModelError($"Sections[{i}].Content",
                        $"{Sections[i].Label} cannot be empty.");
                }
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            foreach (var section in Sections)
            {
                _context.Attach(section).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "About page content has been updated.";
            return RedirectToPage();
        }
    }
}
