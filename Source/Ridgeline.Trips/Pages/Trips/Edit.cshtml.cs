using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Trips.Data;

namespace Ridgeline.Trips.Pages.Trips
{
    /// <summary>
    /// Edits a trip. Only the TITLE can be changed: the date and activity are
    /// fixed once a trip exists, because the site permit depends on them.
    /// </summary>
    public class EditModel : PageModel
    {
        private readonly TripsDbContext _context;

        /// <summary>
        /// The DbContext is supplied by Dependency Injection.
        /// </summary>
        public EditModel(TripsDbContext context)
        {
            _context = context;
        }

        /// <summary>The trip being edited (bound to the form).</summary>
        [BindProperty]
        public Trip Trip { get; set; } = default!;

        /// <summary>
        /// Handles GET requests: loads the trip to show in the form.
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
        /// Handles POST requests: saves the new title.
        /// </summary>
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Load the STORED trip and copy across the title only. This prevents
            // "over-posting": even if someone edits the hidden fields in the
            // browser, the date, activity and permit cannot be changed.
            var trip = await _context.Trips.FirstOrDefaultAsync(t => t.TripId == Trip.TripId);
            if (trip == null)
            {
                return NotFound();
            }

            trip.Title = Trip.Title;
            await _context.SaveChangesAsync();

            TempData["Message"] = $"Trip '{trip.Title}' updated.";
            return RedirectToPage("./Index");
        }
    }
}
