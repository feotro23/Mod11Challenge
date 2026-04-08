using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BangkokSweetheart.Data;
using BangkokSweetheart.Models;

namespace BangkokSweetheart.Pages.Admin
{
    /// <summary>
    /// Admin page for editing the Order page text content.
    /// </summary>
    public class EditOrderModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditOrderModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public List<SiteContent> Sections { get; set; } = new();

        public async Task OnGetAsync()
        {
            Sections = await _context.SiteContents
                .Where(sc => sc.PageKey == "Order")
                .OrderBy(sc => sc.Id)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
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

            TempData["SuccessMessage"] = "Order page content has been updated.";
            return RedirectToPage();
        }
    }
}
