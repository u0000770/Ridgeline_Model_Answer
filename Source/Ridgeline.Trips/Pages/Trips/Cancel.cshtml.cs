using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Trips.Data;
using Ridgeline.Trips.Services;

namespace Ridgeline.Trips.Pages.Trips
{
    /// <summary>
    /// Cancels a trip (based on the scaffolded Delete page). Cancelling:
    ///   1. releases the site permit through the Sites service,
    ///   2. frees the instructors (removes their assignments), and
    ///   3. "soft deletes" the trip - it is kept but hidden from every query.
    /// </summary>
    public class CancelModel : PageModel
    {
        private readonly TripsDbContext _context;
        private readonly SiteService _siteService;

        /// <summary>
        /// The DbContext and SiteService are supplied by Dependency Injection.
        /// </summary>
        public CancelModel(TripsDbContext context, SiteService siteService)
        {
            _context = context;
            _siteService = siteService;
        }

        /// <summary>The trip to cancel (shown on the confirmation page).</summary>
        public Trip Trip { get; set; } = default!;

        /// <summary>A message to show if the trip could not be cancelled.</summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Handles GET requests: shows the "are you sure?" page.
        /// </summary>
        /// <param name="id">The trip id from the URL.</param>
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trip = await _context.Trips.FirstOrDefaultAsync(t => t.TripId == id);
            if (trip == null)
            {
                return NotFound();
            }

            Trip = trip;
            return Page();
        }

        /// <summary>
        /// Handles POST requests: cancels the trip.
        /// </summary>
        /// <param name="id">The trip id from the URL.</param>
        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trip = await _context.Trips
                                     .Include(t => t.Assignments)
                                     .FirstOrDefaultAsync(t => t.TripId == id);
            if (trip == null)
            {
                return NotFound();
            }

            // 1. Release the site FIRST. If the Sites service is down we stop here,
            //    so we never end up with a cancelled trip still holding a site.
            if (trip.PermitReference != null)
            {
                try
                {
                    await _siteService.ReleasePermitAsync(trip.PermitReference);
                }
                catch (HttpRequestException)
                {
                    Trip = trip;
                    ErrorMessage = "The Sites service is unavailable - the trip has NOT been cancelled.";
                    return Page();
                }

                trip.PermitReference = null;
            }

            // 2. Free the instructors so they can be assigned to other trips that day
            if (trip.Assignments != null)
            {
                _context.Assignments.RemoveRange(trip.Assignments);
            }

            // 3. Soft delete - the global query filter now hides this trip
            trip.IsCancelled = true;
            await _context.SaveChangesAsync();

            TempData["Message"] = $"Trip '{trip.Title}' cancelled.";
            return RedirectToPage("./Index");
        }
    }
}
