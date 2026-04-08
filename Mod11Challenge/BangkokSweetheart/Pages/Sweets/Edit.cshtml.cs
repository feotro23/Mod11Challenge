using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BangkokSweetheart.Data;
using BangkokSweetheart.Models;

namespace BangkokSweetheart.Pages.Sweets
{
    /// <summary>
    /// Edit page — updates an existing sweet in the database.
    /// Demonstrates the Update operation in CRUD:
    ///   1. GET: Load existing sweet by ID, populate form
    ///   2. POST: Validate → Update in DB → Redirect
    /// Uses concurrency handling to prevent lost updates.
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
        public Sweet Sweet { get; set; } = default!;

        /// <summary>
        /// Optional file upload — if provided, saves to wwwroot/Images
        /// and updates the ImageUrl.
        /// </summary>
        [BindProperty]
        public IFormFile? ImageUpload { get; set; }

        /// <summary>
        /// GET: Load the sweet from the database by its ID (from the route).
        /// Returns 404 if the sweet doesn't exist.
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

            // Populate the bound property with existing data
            Sweet = sweet;
            return Page();
        }

        /// <summary>
        /// POST: Validate and save the updated sweet to the database.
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
                Sweet.ImageUrl = await SaveUploadedFileAsync(ImageUpload);
            }

            // Attach the modified entity and mark it as changed
            _context.Attach(Sweet).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Handle the case where the sweet was deleted by another user
                if (!await _context.Sweets.AnyAsync(s => s.Id == Sweet.Id))
                {
                    return NotFound();
                }
                throw; // Re-throw if it's a different concurrency issue
            }

            TempData["SuccessMessage"] = $"'{Sweet.Name}' has been updated.";
            return RedirectToPage("/Sweets/Index");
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
