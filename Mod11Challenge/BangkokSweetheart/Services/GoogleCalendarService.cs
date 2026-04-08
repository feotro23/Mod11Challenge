using BangkokSweetheart.Models;

namespace BangkokSweetheart.Services
{
    /// <summary>
    /// Fetches events from an iCal/webcal feed (Apple Calendar, Google Calendar, etc.)
    /// and converts them to our Event model. Parses the .ics format directly.
    /// </summary>
    public class GoogleCalendarService
    {
        private readonly HttpClient _httpClient;
        private readonly string _calendarUrl;

        public GoogleCalendarService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            // Convert webcal:// to https:// for fetching
            var url = configuration["GoogleCalendar:CalendarId"] ?? "";
            _calendarUrl = url.Replace("webcal://", "https://");
        }

        /// <summary>
        /// Fetches upcoming events from the iCal feed.
        /// Returns an empty list if the fetch fails (graceful degradation).
        /// </summary>
        public async Task<List<Event>> GetUpcomingEventsAsync()
        {
            try
            {
                var response = await _httpClient.GetStringAsync(_calendarUrl);
                return ParseICalFeed(response);
            }
            catch
            {
                return new List<Event>();
            }
        }

        /// <summary>
        /// Parses an iCal (.ics) feed into Event objects.
        /// Only returns future events.
        /// </summary>
        private List<Event> ParseICalFeed(string icsContent)
        {
            var events = new List<Event>();
            var now = DateTime.UtcNow;

            // Split into VEVENT blocks
            var blocks = icsContent.Split("BEGIN:VEVENT");

            foreach (var block in blocks.Skip(1)) // Skip the VCALENDAR header
            {
                var eventEnd = block.IndexOf("END:VEVENT");
                if (eventEnd < 0) continue;
                var eventBlock = block.Substring(0, eventEnd);

                var summary = GetICalProperty(eventBlock, "SUMMARY");
                var description = GetICalProperty(eventBlock, "DESCRIPTION");
                var location = GetICalProperty(eventBlock, "LOCATION");
                var dtStart = GetICalProperty(eventBlock, "DTSTART");
                var dtEnd = GetICalProperty(eventBlock, "DTEND");

                if (string.IsNullOrEmpty(summary)) continue;

                var startDate = ParseICalDateTime(dtStart);
                var endDate = ParseICalDateTime(dtEnd);

                // Only include future events
                if (endDate < now) continue;

                // Unescape iCal special characters
                summary = UnescapeIcal(summary);
                description = UnescapeIcal(description);
                location = UnescapeIcal(location);

                events.Add(new Event
                {
                    Id = 0,
                    Name = summary,
                    Description = description ?? "",
                    Location = location ?? "TBD",
                    StartDate = startDate,
                    EndDate = endDate,
                    IsPublished = true,
                    CreatedAt = DateTime.UtcNow
                });
            }

            return events.OrderBy(e => e.StartDate).ToList();
        }

        /// <summary>
        /// Extracts a property value from an iCal event block.
        /// Handles properties with parameters (e.g., DTSTART;TZID=America/Chicago:20260411T100000)
        /// and folded lines (continuation lines starting with a space).
        /// </summary>
        private string? GetICalProperty(string block, string propertyName)
        {
            var lines = block.Split('\n');
            string? value = null;

            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i].TrimEnd('\r');

                // Check if line starts with the property name
                if (line.StartsWith(propertyName + ":") || line.StartsWith(propertyName + ";"))
                {
                    // Extract value after the colon
                    var colonIndex = line.IndexOf(':');
                    if (colonIndex >= 0)
                    {
                        value = line.Substring(colonIndex + 1);
                    }

                    // Handle folded lines (continuation lines start with space or tab)
                    while (i + 1 < lines.Length)
                    {
                        var nextLine = lines[i + 1].TrimEnd('\r');
                        if (nextLine.StartsWith(" ") || nextLine.StartsWith("\t"))
                        {
                            value += nextLine.Substring(1);
                            i++;
                        }
                        else break;
                    }

                    return value;
                }
            }

            return null;
        }

        /// <summary>
        /// Parses iCal date/time formats:
        /// - 20260411T150000Z (UTC)
        /// - 20260411T100000 (local)
        /// - 20260411 (all-day)
        /// </summary>
        private DateTime ParseICalDateTime(string? dtValue)
        {
            if (string.IsNullOrEmpty(dtValue))
                return DateTime.UtcNow;

            dtValue = dtValue.Trim();

            // Try UTC format: 20260411T150000Z
            if (dtValue.EndsWith("Z") && dtValue.Length >= 15)
            {
                if (DateTime.TryParseExact(dtValue, "yyyyMMdd'T'HHmmss'Z'",
                    null, System.Globalization.DateTimeStyles.AssumeUniversal |
                    System.Globalization.DateTimeStyles.AdjustToUniversal, out var utcDate))
                    return utcDate;
            }

            // Try local format: 20260411T100000
            if (dtValue.Contains('T') && dtValue.Length >= 15)
            {
                if (DateTime.TryParseExact(dtValue.Substring(0, 15), "yyyyMMdd'T'HHmmss",
                    null, System.Globalization.DateTimeStyles.None, out var localDate))
                    return localDate;
            }

            // Try date-only format: 20260411
            if (dtValue.Length >= 8)
            {
                if (DateTime.TryParseExact(dtValue.Substring(0, 8), "yyyyMMdd",
                    null, System.Globalization.DateTimeStyles.None, out var dateOnly))
                    return dateOnly;
            }

            return DateTime.UtcNow;
        }

        /// <summary>
        /// Unescapes iCal special characters.
        /// </summary>
        private string UnescapeIcal(string? value)
        {
            if (string.IsNullOrEmpty(value)) return value ?? "";
            return value
                .Replace("\\n", "\n")
                .Replace("\\,", ",")
                .Replace("\\;", ";")
                .Replace("\\\\", "\\");
        }
    }
}
