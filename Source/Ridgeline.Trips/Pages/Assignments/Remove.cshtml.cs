using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Trips.Data;

namespace Ridgeline.Trips.Pages.Assignments
{
    /// <summary>
    /// Removes an instructor from a trip. Based on the scaffolded Delete page,
    /// changed to use the composite key (tripId + instructorId).
    /// Only senior instructors and managers can use this page.
    /// </summary>
    [Authorize(Roles = Roles.ManagerOrSeniorInstructor)]
    public class RemoveModel : PageModel
    {
        private readonly TripsDbContext _context;

        /// <summary>
        /// The DbContext is supplied by Dependency Injection.
        /// </summary>
        public RemoveModel(TripsDbContext context)
        {
            _context = context;
        }

        /// <summary>The assignment to remove, with its trip and instructor loaded.</summary>
        public Assignment Assignment { get; set; } = default!;

        /// <summary>
        /// Handles GET requests: shows the "are you sure?" page.
        /// </summary>
        /// <param name="tripId">The trip id from the URL.</param>
        /// <param name="instructorId">The instructor id from the URL.</param>
        public async Task<IActionResult> OnGetAsync(int? tripId, int? instructorId)
        {
            if (tripId == null || instructorId == null)
            {
                return NotFound();
            }

            var assignment = await _context.Assignments
                                           .Include(a => a.Trip)
                                           .Include(a => a.Instructor)
                                           .FirstOrDefaultAsync(a => a.TripId == tripId && a.InstructorId == instructorId);
            if (assignment == null)
            {
                return NotFound();
            }

            Assignment = assignment;
            return Page();
        }

        /// <summary>
        /// Handles POST requests: removes the assignment.
        /// </summary>
        /// <param name="tripId">The trip id from the URL.</param>
        /// <param name="instructorId">The instructor id from the URL.</param>
        public async Task<IActionResult> OnPostAsync(int? tripId, int? instructorId)
        {
            if (tripId == null || instructorId == null)
            {
                return NotFound();
            }

            var assignment = await _context.Assignments
                                           .FirstOrDefaultAsync(a => a.TripId == tripId && a.InstructorId == instructorId);
            if (assignment != null)
            {
                _context.Assignments.Remove(assignment);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Instructor removed from the trip.";
            }

            return RedirectToPage("./Index", new { tripId });
        }
    }
}
