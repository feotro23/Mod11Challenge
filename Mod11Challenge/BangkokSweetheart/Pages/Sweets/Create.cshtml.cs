using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BangkokSweetheart.Data;
using BangkokSweetheart.Models;

namespace BangkokSweetheart.Pages.Sweets
{
    /// <summary>
    /// Create page — adds a new sweet to the database.
    /// Demonstrates the full Create operation in CRUD:
    ///   1. GET: Display empty form
    ///   2. POST: Validate → Save to DB → Redirect with success message
    /// </summary>
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CreateModel(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        /// <summary>
        /// The sweet being created, bound to the form via [BindProperty].
        /// Data Annotations on the Sweet model handle all validation.
        /// </summary>
        [BindProperty]
        public Sweet Sweet { get; set; } = new();

        /// <summary>
        /// Optional file upload — if provided, saves to wwwroot/Images
        /// and sets the ImageUrl automatically.
        /// </summary>
        [BindProperty]
        public IFormFile? ImageUpload { get; set; }

        // GET: Display the empty creation form
        public void OnGet()
        {
        }

        /// <summary>
        /// POST: Validate the form data and insert the new sweet into the database.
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

            // Set the creation timestamp
            Sweet.CreatedAt = DateTime.UtcNow;

            // Add the new sweet to the EF Core context and save
            _context.Sweets.Add(Sweet);
            await _context.SaveChangesAsync();

            // Success message via TempData (survives the redirect)
            TempData["SuccessMessage"] = $"'{Sweet.Name}' has been added to the menu!";

            // PRG: Redirect to the admin index page
            return RedirectToPage("/Sweets/Index");
        }

        /// <summary>
        /// Saves an uploaded file to wwwroot/Images with a unique filename.
        /// Returns the relative URL path (e.g., "/Images/abc123_photo.jpg").
        /// </summary>
        private async Task<string> SaveUploadedFileAsync(IFormFile file)
        {
            // Ensure the Images folder exists
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "Images");
            Directory.CreateDirectory(uploadsFolder);

            // Generate a unique filename to avoid collisions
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
