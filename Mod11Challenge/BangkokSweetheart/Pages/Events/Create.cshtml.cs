using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BangkokSweetheart.Data;
using BangkokSweetheart.Models;

namespace BangkokSweetheart.Pages.Events
{
    /// <summary>
    /// Create page — adds a new event to the database.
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
        /// The event being created, bound to the form via [BindProperty].
        /// Data Annotations on the Event model handle all validation.
        /// </summary>
        [BindProperty]
        public Event Event { get; set; } = new();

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
        /// POST: Validate the form data and insert the new event into the database.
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

            // Set the creation timestamp
            Event.CreatedAt = DateTime.UtcNow;

            // Add the new event to the EF Core context and save
            _context.Events.Add(Event);
            await _context.SaveChangesAsync();

            // Success message via TempData (survives the redirect)
            TempData["SuccessMessage"] = $"'{Event.Name}' has been added!";

            // PRG: Redirect to the admin index page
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
