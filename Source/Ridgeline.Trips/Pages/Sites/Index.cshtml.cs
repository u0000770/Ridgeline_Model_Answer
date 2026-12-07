using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Ridgeline.Trips.Dtos;
using Ridgeline.Trips.Services;

namespace Ridgeline.Trips.Pages.Sites
{
    /// <summary>
    /// "Find a Site": searches the Sites service for sites that suit an activity
    /// and are free between two dates. Each result links to the Create Trip
    /// page with the activity, date and site already filled in.
    /// </summary>
    public class IndexModel : PageModel
    {
        private readonly SiteService _siteService;

        /// <summary>
        /// The SiteService is supplied by Dependency Injection. This page does
        /// not use the database at all.
        /// </summary>
        public IndexModel(SiteService siteService)
        {
            _siteService = siteService;
        }

        // The search values are bound from the query string because the search
        // form uses method="get". SupportsGet = true is needed for that, as
        // [BindProperty] normally only binds on POST. Using GET also means a
        // search can be bookmarked or shared as a link.

        /// <summary>The activity code to search for (e.g. "KAY").</summary>
        [BindProperty(SupportsGet = true)]
        [Display(Name = "Activity")]
        public string? ActivityType { get; set; }

        /// <summary>The first date to search (defaults to today).</summary>
        [BindProperty(SupportsGet = true)]
        [DataType(DataType.Date)]
        [Display(Name = "From")]
        public DateTime BeginDate { get; set; } = DateTime.Today;

        /// <summary>The last date to search (defaults to three months from today).</summary>
        [BindProperty(SupportsGet = true)]
        [DataType(DataType.Date)]
        [Display(Name = "To")]
        public DateTime EndDate { get; set; } = DateTime.Today.AddMonths(3);

        /// <summary>The options for the activity drop down.</summary>
        public List<SelectListItem> ActivityTypeItems { get; set; } = [];

        /// <summary>The search results.</summary>
        public List<AvailabilityDto> AvailableSites { get; set; } = [];

        /// <summary>A message to show if the search could not be run.</summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Handles GET requests: always loads the activity drop down, and runs
        /// the search if an activity has been chosen.
        /// </summary>
        public async Task OnGetAsync()
        {
            try
            {
                ActivityTypeItems = await _siteService.GetActivityTypeSelectListAsync();

                // No activity chosen yet = the page has just been opened, so no search
                if (string.IsNullOrEmpty(ActivityType))
                {
                    return;
                }

                if (EndDate < BeginDate)
                {
                    ErrorMessage = "The 'To' date must be on or after the 'From' date.";
                    return;
                }

                AvailableSites = await _siteService.GetAvailabilityAsync(ActivityType, BeginDate, EndDate);
            }
            catch (HttpRequestException)
            {
                ErrorMessage = "The Sites service is unavailable - please try again later.";
            }
        }
    }
}
