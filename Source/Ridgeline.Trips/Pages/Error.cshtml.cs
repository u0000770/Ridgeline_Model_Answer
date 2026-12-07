using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Ridgeline.Trips.Pages
{
    /// <summary>
    /// The error page shown (outside Development) when an unhandled exception
    /// occurs. It is set up by app.UseExceptionHandler("/Error") in Program.cs.
    /// </summary>
    // The error page must never be cached, and must work even if the request
    // that failed was a form post without a valid antiforgery token.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [IgnoreAntiforgeryToken]
    public class ErrorModel : PageModel
    {
        /// <summary>
        /// An id for the failed request, which can be matched against the logs.
        /// </summary>
        public string? RequestId { get; set; }

        /// <summary>
        /// True if there is a request id to show.
        /// </summary>
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

        /// <summary>
        /// Handles GET requests: records the id of the request that failed.
        /// </summary>
        public void OnGet()
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        }
    }
}
