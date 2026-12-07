using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Trips.Data;
using Ridgeline.Trips.Dtos;
using Ridgeline.Trips.Services;

namespace Ridgeline.Trips.Pages.Trips
{
    /// <summary>
    /// Reserves a site for an existing trip: lists the sites that are suitable
    /// for the trip's activity and free on its date, and requests a permit for
    /// the one the user picks. Any previous permit is released.
    /// </summary>
    public class ReserveSiteModel : PageModel
    {
        private readonly TripsDbContext _context;
        private readonly SiteService _siteService;

        /// <summary>
        /// The DbContext and SiteService are supplied by Dependency Injection.
        /// </summary>
        public ReserveSiteModel(TripsDbContext context, SiteService siteService)
        {
            _context = context;
            _siteService = siteService;
        }

        /// <summary>The trip a site is being reserved for.</summary>
        public Trip Trip { get; set; } = default!;

        /// <summary>The suitable sites that are free on the trip's date.</summary>
        public List<AvailabilityDto> AvailableSites { get; set; } = [];

        /// <summary>The trip's current permit, or null if it has none.</summary>
        public PermitDto? CurrentPermit { get; set; }

        /// <summary>A message to show if the Sites service could not be reached.</summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Handles GET requests: finds the suitable, free sites.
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

            try
            {
                // Search a single day: begin date and end date are both the trip date
                AvailableSites = await _siteService.GetAvailabilityAsync(trip.ActivityTypeId, trip.Date, trip.Date);

                if (trip.PermitReference != null)
                {
                    CurrentPermit = await _siteService.GetPermitAsync(trip.PermitReference);
                }
            }
            catch (HttpRequestException)
            {
                ErrorMessage = "The Sites service is unavailable - please try again later.";
            }

            return Page();
        }

        /// <summary>
        /// Handles POST requests: reserves the chosen site, then releases the
        /// trip's previous site (if it had one).
        /// </summary>
        /// <param name="id">The trip id (from the URL).</param>
        /// <param name="siteCode">The code of the chosen site (from the form).</param>
        public async Task<IActionResult> OnPostAsync(int id, string siteCode)
        {
            var trip = await _context.Trips.FirstOrDefaultAsync(t => t.TripId == id);
            if (trip == null)
            {
                return NotFound();
            }

            try
            {
                // Reserve the new site first, so the trip is never left with no site
                // if the new reservation fails
                var permit = await _siteService.RequestPermitAsync(siteCode, trip.Date);
                if (permit == null)
                {
                    TempData["Message"] = "That site is no longer available - please pick another.";
                    return RedirectToPage("./ReserveSite", new { id });
                }

                // Then release the old site (if there was one)
                if (trip.PermitReference != null)
                {
                    await _siteService.ReleasePermitAsync(trip.PermitReference);
                }

                trip.PermitReference = permit.Reference;
                await _context.SaveChangesAsync();
            }
            catch (HttpRequestException)
            {
                TempData["Message"] = "The Sites service is unavailable - the site was not reserved.";
                return RedirectToPage("./ReserveSite", new { id });
            }

            TempData["Message"] = $"Site reserved for '{trip.Title}'.";
            return RedirectToPage("./Details", new { id });
        }
    }
}
