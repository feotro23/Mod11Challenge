using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BangkokSweetheart.Data;
using BangkokSweetheart.Models;

namespace BangkokSweetheart.Pages.Events
{
    /// <summary>
    /// Delete page — removes an event from the database.
    /// Demonstrates the Delete operation in CRUD with a confirmation step:
    ///   1. GET: Load and display the event details for confirmation
    ///   2. POST: Actually delete the record from the database
    /// </summary>
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// The event to be deleted — displayed for user confirmation.
        /// Bound so the ID is available on POST.
        /// </summary>
        [BindProperty]
        public Event Event { get; set; } = default!;

        /// <summary>
        /// GET: Load the event details for the confirmation page.
        /// </summary>
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evt = await _context.Events.FindAsync(id);

            if (evt == null)
            {
                return NotFound();
            }

            Event = evt;
            return Page();
        }

        /// <summary>
        /// POST: Delete the event from the database after confirmation.
        /// </summary>
        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evt = await _context.Events.FindAsync(id);

            if (evt == null)
            {
                return NotFound();
            }

            // Remove from the context and save
            _context.Events.Remove(evt);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"'{evt.Name}' has been deleted.";
            return RedirectToPage("/Events/Index");
        }
    }
}
