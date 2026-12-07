using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Ridgeline.Trips.Pages
{
    /// <summary>
    /// The home page. It has no data to load - the view decides what to show
    /// depending on whether the user is logged in.
    /// </summary>
    public class IndexModel : PageModel
    {
        /// <summary>
        /// Handles GET requests for the home page. Nothing to do.
        /// </summary>
        public void OnGet()
        {
        }
    }
}
