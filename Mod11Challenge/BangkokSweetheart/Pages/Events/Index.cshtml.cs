using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BangkokSweetheart.Data;
using BangkokSweetheart.Models;
using BangkokSweetheart.Services;

namespace BangkokSweetheart.Pages.Events
{
    /// <summary>
    /// Admin dashboard — lists all events from both the database and
    /// the boss's iCal calendar feed. Database events can be edited/deleted;
    /// calendar events are read-only.
    /// </summary>
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly GoogleCalendarService _calendarService;

        public IndexModel(ApplicationDbContext context, GoogleCalendarService calendarService)
        {
            _context = context;
            _calendarService = calendarService;
        }

        // Events from the database (editable)
        public List<Event> DbEvents { get; set; } = new();

        // Events from the iCal feed (read-only)
        public List<Event> CalendarEvents { get; set; } = new();

        public async Task OnGetAsync()
        {
            DbEvents = await _context.Events
                .OrderBy(e => e.StartDate)
                .ToListAsync();

            var calEvents = await _calendarService.GetUpcomingEventsAsync();

            // Remove duplicates already in the DB
            CalendarEvents = calEvents
                .Where(cal => !DbEvents.Any(db =>
                    db.Name.Equals(cal.Name, StringComparison.OrdinalIgnoreCase) &&
                    db.StartDate.Date == cal.StartDate.Date))
                .ToList();
        }

        /// <summary>
        /// POST: Import an iCal event into the database so it can be edited (add image, etc.)
        /// </summary>
        public async Task<IActionResult> OnPostImportAsync(string name, string description,
            string location, DateTime startDate, DateTime endDate)
        {
            var evt = new Event
            {
                Name = name,
                Description = string.IsNullOrEmpty(description) ? "Imported from calendar" : description,
                Location = string.IsNullOrEmpty(location) ? "TBD" : location,
                StartDate = startDate,
                EndDate = endDate,
                IsPublished = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Events.Add(evt);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"'{evt.Name}' imported! You can now edit it to add an image.";
            return RedirectToPage("/Events/Edit", new { id = evt.Id });
        }
    }
}
