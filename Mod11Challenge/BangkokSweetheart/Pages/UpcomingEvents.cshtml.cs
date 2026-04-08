using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BangkokSweetheart.Data;
using BangkokSweetheart.Models;
using BangkokSweetheart.Services;

namespace BangkokSweetheart.Pages
{
    /// <summary>
    /// Public-facing Events page — shows upcoming events from both
    /// the database and the boss's Google Calendar.
    /// </summary>
    public class UpcomingEventsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly GoogleCalendarService _calendarService;

        public UpcomingEventsModel(ApplicationDbContext context, GoogleCalendarService calendarService)
        {
            _context = context;
            _calendarService = calendarService;
        }

        public List<Event> UpcomingEvents { get; set; } = new();
        public List<Event> PastEvents { get; set; } = new();

        public async Task OnGetAsync()
        {
            var now = DateTime.UtcNow;

            // Load upcoming events from the database
            var dbEvents = await _context.Events
                .Where(e => e.IsPublished && e.EndDate >= now)
                .ToListAsync();

            // Load upcoming events from Google Calendar
            var calendarEvents = await _calendarService.GetUpcomingEventsAsync();

            // Merge and deduplicate (by name + date), then sort by start date
            var allUpcoming = new List<Event>(dbEvents);
            foreach (var calEvent in calendarEvents)
            {
                // Skip if a DB event with the same name on the same day already exists
                var isDuplicate = dbEvents.Any(db =>
                    db.Name.Equals(calEvent.Name, StringComparison.OrdinalIgnoreCase) &&
                    db.StartDate.Date == calEvent.StartDate.Date);

                if (!isDuplicate)
                {
                    allUpcoming.Add(calEvent);
                }
            }

            UpcomingEvents = allUpcoming
                .OrderBy(e => e.StartDate)
                .ToList();

            // Past events from DB only
            PastEvents = await _context.Events
                .Where(e => e.IsPublished && e.EndDate < now)
                .OrderByDescending(e => e.StartDate)
                .Take(5)
                .ToListAsync();
        }
    }
}
