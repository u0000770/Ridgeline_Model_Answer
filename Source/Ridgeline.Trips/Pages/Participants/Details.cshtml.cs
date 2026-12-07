using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Trips.Data;

namespace Ridgeline.Trips.Pages.Participants
{
    /// <summary>
    /// Shows one participant and the trips they are booked on, with their
    /// attendance at each.
    /// </summary>
    public class DetailsModel : PageModel
    {
        private readonly TripsDbContext _context;

        /// <summary>
        /// The DbContext is supplied by Dependency Injection.
        /// </summary>
        public DetailsModel(TripsDbContext context)
        {
            _context = context;
        }

        /// <summary>The participant, with their bookings (and each booking's trip) loaded.</summary>
        public Participant Participant { get; set; } = default!;

        /// <summary>
        /// Handles GET requests: loads the participant and their trips.
        /// </summary>
        /// <param name="id">The participant id from the URL.</param>
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Include the bookings, then each booking's trip. Bookings for cancelled
            // trips are left out by the query filter on TripBooking.
            var participant = await _context.Participants
                                            .Include(p => p.TripBookings!)
                                            .ThenInclude(tb => tb.Trip)
                                            .FirstOrDefaultAsync(p => p.ParticipantId == id);
            if (participant == null)
            {
                return NotFound();
            }

            Participant = participant;
            return Page();
        }
    }
}
