using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Trips.Data;
using Ridgeline.Trips.Dtos;
using Ridgeline.Trips.Services;
using Ridgeline.Trips.ViewModels;

namespace Ridgeline.Trips.Pages.Trips
{
    /// <summary>
    /// Shows everything about one trip: its site (from the Sites service),
    /// its instructors (with warnings) and its participants.
    /// </summary>
    public class DetailsModel : PageModel
    {
        private readonly TripsDbContext _context;
        private readonly SiteService _siteService;

        /// <summary>
        /// The DbContext and SiteService are supplied by Dependency Injection.
        /// </summary>
        public DetailsModel(TripsDbContext context, SiteService siteService)
        {
            _context = context;
            _siteService = siteService;
        }

        /// <summary>The trip, with its bookings and assignments loaded.</summary>
        public Trip Trip { get; set; } = default!;

        /// <summary>The summary of the trip, including the warnings.</summary>
        public TripVM Summary { get; set; } = default!;

        /// <summary>The permit and site details, or null if no site is reserved.</summary>
        public PermitDto? Permit { get; set; }

        /// <summary>A message to show if the Sites service could not be reached.</summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Handles GET requests: loads the trip and the site details.
        /// </summary>
        /// <param name="id">The trip id from the URL.</param>
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Load the trip together with its participants and instructors
            var trip = await _context.Trips
                                     .Include(t => t.TripBookings!)
                                     .ThenInclude(tb => tb.Participant)
                                     .Include(t => t.Assignments!)
                                     .ThenInclude(a => a.Instructor)
                                     .FirstOrDefaultAsync(t => t.TripId == id);
            if (trip == null)
            {
                return NotFound();
            }

            Trip = trip;
            Summary = TripVM.FromTrip(trip);

            // Add the activity name and site details from the Sites service
            try
            {
                Summary.ActivityTitle = await _siteService.GetActivityTitleAsync(trip.ActivityTypeId);

                if (trip.PermitReference != null)
                {
                    Permit = await _siteService.GetPermitAsync(trip.PermitReference);
                }
            }
            catch (HttpRequestException)
            {
                ErrorMessage = "The Sites service is unavailable - site details cannot be shown.";
            }

            return Page();
        }
    }
}
