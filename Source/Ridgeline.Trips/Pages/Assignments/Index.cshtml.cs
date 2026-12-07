using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Trips.Data;
using Ridgeline.Trips.ViewModels;

namespace Ridgeline.Trips.Pages.Assignments
{
    /// <summary>
    /// The instructors assigned to one trip, with the lead instructor and
    /// ratio warnings. Any logged-in user can view this page; only senior
    /// instructors and managers can add or remove instructors.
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

        /// <summary>The trip, with its bookings and assignments (and instructors) loaded.</summary>
        public Trip Trip { get; set; } = default!;

        /// <summary>The summary of the trip, including the warnings.</summary>
        public TripVM Summary { get; set; } = default!;

        /// <summary>The assignments in surname order (for the table).</summary>
        public IList<Assignment> Assignments { get; set; } = [];

        /// <summary>
        /// Handles GET requests: loads the trip and its instructors.
        /// </summary>
        /// <param name="tripId">The trip id from the URL.</param>
        public async Task<IActionResult> OnGetAsync(int? tripId)
        {
            if (tripId == null)
            {
                return NotFound();
            }

            // Bookings are loaded only so the participant count (for the ratio) is right
            var trip = await _context.Trips
                                     .Include(t => t.TripBookings)
                                     .Include(t => t.Assignments!)
                                     .ThenInclude(a => a.Instructor)
                                     .FirstOrDefaultAsync(t => t.TripId == tripId);
            if (trip == null)
            {
                return NotFound();
            }

            Trip = trip;
            Summary = TripVM.FromTrip(trip);
            Assignments = (trip.Assignments ?? [])
                              .OrderBy(a => a.Instructor!.LastName)
                              .ToList();
            return Page();
        }
    }
}
