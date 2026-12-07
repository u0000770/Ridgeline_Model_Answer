using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Trips.Data;

namespace Ridgeline.Trips.Pages.TripBookings
{
    /// <summary>
    /// The participants booked on one trip, with a button to register each
    /// participant's attendance (based on the scaffolded List page).
    /// </summary>
    public class IndexModel : PageModel
    {
        private readonly TripsDbContext _context;

        /// <summary>
        /// The DbContext is supplied by Dependency Injection.
        /// </summary>
        public IndexModel(TripsDbContext context)
        {
            _context = context;
        }

        /// <summary>The trip whose bookings are shown.</summary>
        public Trip Trip { get; set; } = default!;

        /// <summary>The bookings, each with its participant loaded.</summary>
        public IList<TripBooking> TripBookings { get; set; } = [];

        /// <summary>
        /// Handles GET requests: loads the trip and its bookings.
        /// </summary>
        /// <param name="tripId">The trip id from the URL.</param>
        public async Task<IActionResult> OnGetAsync(int? tripId)
        {
            if (tripId == null)
            {
                return NotFound();
            }

            var trip = await _context.Trips.FirstOrDefaultAsync(t => t.TripId == tripId);
            if (trip == null)
            {
                return NotFound();
            }

            Trip = trip;
            TripBookings = await _context.TripBookings
                                         .Where(tb => tb.TripId == tripId)
                                         .Include(tb => tb.Participant)
                                         .OrderBy(tb => tb.Participant!.LastName)
                                         .ToListAsync();
            return Page();
        }

        /// <summary>
        /// Handles POST requests from the "Register Attendance" / "Undo" buttons.
        /// The handler name "Attendance" matches asp-page-handler="Attendance" in
        /// the view (Razor Pages calls OnPost + HandlerName + Async).
        /// </summary>
        /// <param name="tripId">The trip id (from the form).</param>
        /// <param name="participantId">The participant id (from the form).</param>
        public async Task<IActionResult> OnPostAttendanceAsync(int tripId, int participantId)
        {
            // Find the booking by its composite key
            var tripBooking = await _context.TripBookings
                                            .FirstOrDefaultAsync(tb => tb.TripId == tripId && tb.ParticipantId == participantId);
            if (tripBooking == null)
            {
                return NotFound();
            }

            // Toggle: attended becomes not attended, and vice versa (so mistakes can be undone)
            tripBooking.Attended = !tripBooking.Attended;
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index", new { tripId });
        }
    }
}
