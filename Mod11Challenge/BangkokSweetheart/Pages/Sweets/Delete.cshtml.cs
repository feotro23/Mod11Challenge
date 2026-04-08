using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BangkokSweetheart.Data;
using BangkokSweetheart.Models;

namespace BangkokSweetheart.Pages.Sweets
{
    /// <summary>
    /// Delete page — removes a sweet from the database.
    /// Demonstrates the Delete operation in CRUD with a confirmation step:
    ///   1. GET: Load and display the sweet details for confirmation
    ///   2. POST: Actually delete the record from the database
    /// This two-step pattern prevents accidental deletions.
    /// </summary>
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// The sweet to be deleted — displayed for user confirmation.
        /// Bound so the ID is available on POST.
        /// </summary>
        [BindProperty]
        public Sweet Sweet { get; set; } = default!;

        /// <summary>
        /// Whether any orders reference this sweet (prevents orphaned orders).
        /// </summary>
        public bool HasOrders { get; set; }

        /// <summary>
        /// GET: Load the sweet details for the confirmation page.
        /// </summary>
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sweet = await _context.Sweets.FindAsync(id);

            if (sweet == null)
            {
                return NotFound();
            }

            Sweet = sweet;

            // Check if any orders reference this sweet
            HasOrders = await _context.OrderItems.AnyAsync(oi => oi.SweetId == id);

            return Page();
        }

        /// <summary>
        /// POST: Delete the sweet from the database after confirmation.
        /// If orders exist for this sweet, prevent deletion to maintain
        /// referential integrity (configured in DbContext as Restrict).
        /// </summary>
        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sweet = await _context.Sweets.FindAsync(id);

            if (sweet == null)
            {
                return NotFound();
            }

            // Check for existing orders before attempting delete
            var hasOrders = await _context.OrderItems.AnyAsync(oi => oi.SweetId == id);
            if (hasOrders)
            {
                TempData["SuccessMessage"] =
                    $"Cannot delete '{sweet.Name}' — it has existing orders. " +
                    "Mark it as unavailable instead.";
                return RedirectToPage("/Sweets/Index");
            }

            // Remove from the context and save
            _context.Sweets.Remove(sweet);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"'{sweet.Name}' has been deleted from the menu.";
            return RedirectToPage("/Sweets/Index");
        }
    }
}
