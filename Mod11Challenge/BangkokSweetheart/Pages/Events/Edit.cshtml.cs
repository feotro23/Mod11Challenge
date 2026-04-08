using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BangkokSweetheart.Data;
using BangkokSweetheart.Models;

namespace BangkokSweetheart.Pages.Events
{
    /// <summary>
    /// Edit page — updates an existing event in the database.
    /// Demonstrates the Update operation in CRUD:
    ///   1. GET: Load existing event by ID, populate form
    ///   2. POST: Validate → Update in DB → Redirect
    /// </summary>
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public EditModel(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [BindProperty]
        public Event Event { get; set; } = default!;

        /// <summary>
        /// Optional file upload — if provided, saves to wwwroot/Images
        /// and updates the ImageUrl.
        /// </summary>
        [BindProperty]
        public IFormFile? ImageUpload { get; set; }

        /// <summary>
        /// GET: Load the event from the database by its ID (from the route).
        /// Returns 404 if the event doesn't exist.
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

            // Populate the bound property with existing data
            Event = evt;
            return Page();
        }

        /// <summary>
        /// POST: Validate and save the updated event to the database.
        /// </summary>
        public async Task<IActionResult> OnPostAsync()
        {
            // Remove ImageUpload from validation (it's not part of the model)
            ModelState.Remove(nameof(ImageUpload));

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Handle file upload — takes priority over the URL field
            if (ImageUpload != null && ImageUpload.Length > 0)
            {
                Event.ImageUrl = await SaveUploadedFileAsync(ImageUpload);
            }

            // Attach the modified entity and mark it as changed
            _context.Attach(Event).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Handle the case where the event was deleted by another user
                if (!await _context.Events.AnyAsync(e => e.Id == Event.Id))
                {
                    return NotFound();
                }
                throw; // Re-throw if it's a different concurrency issue
            }

            TempData["SuccessMessage"] = $"'{Event.Name}' has been updated.";
            return RedirectToPage("/Events/Index");
        }

        /// <summary>
        /// Saves an uploaded file to wwwroot/Images with a unique filename.
        /// Returns the relative URL path (e.g., "/Images/abc123_photo.jpg").
        /// </summary>
        private async Task<string> SaveUploadedFileAsync(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "Images");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueName = Guid.NewGuid().ToString("N")[..8] + "_" + Path.GetFileName(file.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return "/Images/" + uniqueName;
        }
    }
}
