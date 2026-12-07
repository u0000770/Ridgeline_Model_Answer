using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Trips.Data;
using Ridgeline.Trips.Services;
using Ridgeline.Trips.ViewModels;

namespace Ridgeline.Trips.Pages.Trips
{
    /// <summary>
    /// Lists every (non-cancelled) trip with its site, numbers and any
    /// instructor warnings.
    /// </summary>
    public class IndexModel : PageModel
    {
        private readonly TripsDbContext _context;
        private readonly SiteService _siteService;

        /// <summary>
        /// The DbContext and SiteService are supplied by Dependency Injection.
        /// </summary>
        public IndexModel(TripsDbContext context, SiteService siteService)
        {
            _context = context;
            _siteService = siteService;
        }

        /// <summary>The trips to show, as view models.</summary>
        public IList<TripVM> Trips { get; set; } = [];

        /// <summary>A message to show if the Sites service could not be reached.</summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Handles GET requests: loads the trips from the database, then adds
        /// the activity and site names from the Sites service.
        /// </summary>
        public async Task OnGetAsync()
        {
            // Cancelled trips are left out automatically by the global query filter
            var trips = await _context.Trips
                                      .Include(t => t.TripBookings)
                                      .Include(t => t.Assignments!)
                                      .ThenInclude(a => a.Instructor)
                                      .OrderBy(t => t.Date)
                                      .ToListAsync();

            // Convert each entity to a view model (counts and warnings)
            Trips = trips.Select(TripVM.FromTrip).ToList();

            // Add the names that live in the Sites service. If the service is down,
            // the page still works - it just shows the codes instead of the names.
            try
            {
                var activityTypes = await _siteService.GetActivityTypesAsync();

                foreach (var trip in Trips)
                {
                    trip.ActivityTitle = activityTypes.FirstOrDefault(a => a.Id == trip.ActivityTypeId)?.Title
                                         ?? trip.ActivityTypeId;

                    if (trip.PermitReference != null)
                    {
                        var permit = await _siteService.GetPermitAsync(trip.PermitReference);
                        trip.SiteName = permit?.Site?.Name ?? trip.PermitReference;
                    }
                }
            }
            catch (HttpRequestException)
            {
                ErrorMessage = "The Sites service is unavailable - activity and site names cannot be shown.";
            }
        }
    }
}
