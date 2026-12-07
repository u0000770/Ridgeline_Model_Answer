using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Trips.Data;

namespace Ridgeline.Trips.Pages.TripBookings
{
    /// <summary>
    /// Cancels (removes) a participant's booking on an upcoming trip.
    /// Based on the scaffolded Delete page, changed to use the composite key
    /// (tripId + participantId).
    /// </summary>
    public class RemoveModel : PageModel
    {
        private readonly TripsDbContext _context;

        /// <summary>
        /// The DbContext is supplied by Dependency Injection.
        /// </summary>
        public RemoveModel(TripsDbContext context)
        {
            _context = context;
        }

        /// <summary>The booking to remove, with its trip and participant loaded.</summary>
        public TripBooking TripBooking { get; set; } = default!;

        /// <summary>
        /// Handles GET requests: shows the "are you sure?" page.
        /// </summary>
        /// <param name="tripId">The trip id from the URL.</param>
        /// <param name="participantId">The participant id from the URL.</param>
        public async Task<IActionResult> OnGetAsync(int? tripId, int? participantId)
        {
            if (tripId == null || participantId == null)
            {
                return NotFound();
            }

            var tripBooking = await _context.TripBookings
                                            .Include(tb => tb.Trip)
                                            .Include(tb => tb.Participant)
                                            .FirstOrDefaultAsync(tb => tb.TripId == tripId && tb.ParticipantId == participantId);
            if (tripBooking == null)
            {
                return NotFound();
            }

            TripBooking = tripBooking;
            return Page();
        }

        /// <summary>
        /// Handles POST requests: removes the booking if the trip is still upcoming.
        /// </summary>
        /// <param name="tripId">The trip id from the URL.</param>
        /// <param name="participantId">The participant id from the URL.</param>
        public async Task<IActionResult> OnPostAsync(int? tripId, int? participantId)
        {
            if (tripId == null || participantId == null)
            {
                return NotFound();
            }

            var tripBooking = await _context.TripBookings
                                            .Include(tb => tb.Trip)
                                            .FirstOrDefaultAsync(tb => tb.TripId == tripId && tb.ParticipantId == participantId);

            // Business rule: only bookings for trips today or in the future can be cancelled
            // (past bookings are kept as the attendance record). This is checked on the
            // server too, because hiding the link in the view is not enough on its own.
            if (tripBooking != null && tripBooking.Trip!.Date >= DateTime.Today)
            {
                _context.TripBookings.Remove(tripBooking);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Participant booking cancelled.";
            }

            return RedirectToPage("./Index", new { tripId });
        }
    }
}
