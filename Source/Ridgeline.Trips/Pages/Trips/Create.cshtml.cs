using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Ridgeline.Trips.Data;
using Ridgeline.Trips.Services;

namespace Ridgeline.Trips.Pages.Trips
{
    /// <summary>
    /// Creates a new trip. If the user arrived from the "Find a Site" page, the
    /// date, activity and site are already chosen and the site is reserved
    /// (a permit is requested) when the trip is saved.
    /// </summary>
    public class CreateModel : PageModel
    {
        private readonly TripsDbContext _context;
        private readonly SiteService _siteService;

        /// <summary>
        /// The DbContext and SiteService are supplied by Dependency Injection.
        /// </summary>
        public CreateModel(TripsDbContext context, SiteService siteService)
        {
            _context = context;
            _siteService = siteService;
        }

        /// <summary>
        /// The trip being created. [BindProperty] means the posted form values
        /// are copied into it automatically (model binding).
        /// </summary>
        [BindProperty]
        public Trip Trip { get; set; } = default!;

        /// <summary>
        /// The site picked on the Find a Site page, or null if none was picked.
        /// </summary>
        [BindProperty]
        public string? SiteCode { get; set; }

        /// <summary>The options for the activity drop down.</summary>
        public List<SelectListItem> ActivityTypeItems { get; set; } = [];

        /// <summary>A message to show if something went wrong with the Sites service.</summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Handles GET requests: shows an empty form, or a form pre-filled with
        /// the values passed in the query string by the Find a Site page.
        /// </summary>
        /// <param name="activityType">Optional activity code, e.g. "CLB".</param>
        /// <param name="date">Optional trip date.</param>
        /// <param name="siteCode">Optional site code to reserve.</param>
        public async Task<IActionResult> OnGetAsync(string? activityType, DateTime? date, string? siteCode)
        {
            Trip = new Trip
            {
                ActivityTypeId = activityType ?? string.Empty,
                Date = date ?? DateTime.Today.AddDays(1)   // default to tomorrow
            };
            SiteCode = siteCode;

            await LoadActivityTypesAsync();
            return Page();
        }

        /// <summary>
        /// Handles POST requests: validates the form, reserves the site (if one
        /// was picked) and saves the trip.
        /// </summary>
        public async Task<IActionResult> OnPostAsync()
        {
            // Business rule: trips cannot be created in the past
            if (Trip.Date.Date < DateTime.Today)
            {
                ModelState.AddModelError("Trip.Date", "The trip date cannot be in the past.");
            }

            // If anything is invalid, show the form again with the error messages
            if (!ModelState.IsValid)
            {
                await LoadActivityTypesAsync();
                return Page();
            }

            // Store the date only (no time part)
            Trip.Date = Trip.Date.Date;

            // Reserve the site picked on the Find a Site page (if any)
            if (!string.IsNullOrEmpty(SiteCode))
            {
                try
                {
                    var permit = await _siteService.RequestPermitAsync(SiteCode, Trip.Date);
                    if (permit == null)
                    {
                        // Someone else has reserved the site since the search was made
                        ErrorMessage = "The site is no longer available - please pick another site.";
                        await LoadActivityTypesAsync();
                        return Page();
                    }

                    // Keep the permit reference so the trip can find its site later
                    Trip.PermitReference = permit.Reference;
                }
                catch (HttpRequestException)
                {
                    ErrorMessage = "The Sites service is unavailable - the site could not be reserved.";
                    await LoadActivityTypesAsync();
                    return Page();
                }
            }

            _context.Trips.Add(Trip);
            await _context.SaveChangesAsync();

            // Post/Redirect/Get: redirect so refreshing the page does not post again
            TempData["Message"] = $"Trip '{Trip.Title}' created.";
            return RedirectToPage("./Index");
        }

        /// <summary>
        /// Fills the activity drop down from the Sites service.
        /// </summary>
        private async Task LoadActivityTypesAsync()
        {
            try
            {
                ActivityTypeItems = await _siteService.GetActivityTypeSelectListAsync();
            }
            catch (HttpRequestException)
            {
                ErrorMessage = "The Sites service is unavailable - activities cannot be loaded.";
            }
        }
    }
}
