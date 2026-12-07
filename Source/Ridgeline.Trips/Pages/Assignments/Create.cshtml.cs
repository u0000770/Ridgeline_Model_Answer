using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Trips.Data;

namespace Ridgeline.Trips.Pages.Assignments
{
    /// <summary>
    /// Assigns an available instructor to a trip.
    /// Only senior instructors and managers can use this page.
    /// </summary>
    [Authorize(Roles = Roles.ManagerOrSeniorInstructor)]
    public class CreateModel : PageModel
    {
        private readonly TripsDbContext _context;

        /// <summary>
        /// The DbContext is supplied by Dependency Injection.
        /// </summary>
        public CreateModel(TripsDbContext context)
        {
            _context = context;
        }

        /// <summary>The new assignment (bound to the form: TripId and InstructorId).</summary>
        [BindProperty]
        public Assignment Assignment { get; set; } = default!;

        /// <summary>The trip (shown in the page heading).</summary>
        public Trip Trip { get; set; } = default!;

        /// <summary>The options for the instructor drop down.</summary>
        public SelectList InstructorItems { get; set; } = default!;

        /// <summary>
        /// Handles GET requests: shows the form with the available instructors.
        /// </summary>
        /// <param name="tripId">The trip id from the URL.</param>
        public async Task<IActionResult> OnGetAsync(int? tripId)
        {
            if (tripId == null)
            {
                return NotFound();
            }

            var trip = await _context.Trips.FirstOrDefaultAsync(t => t.TripId == tripId);
            if (trip == null)
            {
                return NotFound();
            }

            Trip = trip;
            Assignment = new Assignment { TripId = trip.TripId };
            await LoadAvailableInstructorsAsync(trip);
            return Page();
        }

        /// <summary>
        /// Handles POST requests: checks the instructor is still available and saves.
        /// </summary>
        public async Task<IActionResult> OnPostAsync()
        {
            var trip = await _context.Trips.FirstOrDefaultAsync(t => t.TripId == Assignment.TripId);
            if (trip == null)
            {
                return NotFound();
            }

            Trip = trip;

            // Check again on the server: the instructor may have been assigned
            // elsewhere since the form was shown (or the form may have been tampered with)
            var available = await GetAvailableInstructorsAsync(trip);
            if (!available.Any(i => i.InstructorId == Assignment.InstructorId))
            {
                ModelState.AddModelError("Assignment.InstructorId", "Please select an available instructor.");
            }

            if (!ModelState.IsValid)
            {
                await LoadAvailableInstructorsAsync(trip);
                return Page();
            }

            _context.Assignments.Add(Assignment);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index", new { tripId = Assignment.TripId });
        }

        /// <summary>
        /// The instructors who can be assigned to the trip: those who are not
        /// already on this trip AND are not working on another trip on the same
        /// date (an instructor can only be in one place each day).
        /// </summary>
        private async Task<List<Instructor>> GetAvailableInstructorsAsync(Trip trip)
        {
            return await _context.Instructors
                                 .Where(i => !i.Assignments!.Any(a => a.TripId == trip.TripId
                                                                   || a.Trip!.Date == trip.Date))
                                 .OrderBy(i => i.LastName)
                                 .ToListAsync();
        }

        /// <summary>
        /// Fills the drop down with the available instructors. Lead instructors
        /// are labelled so the user can easily fix a "no lead instructor" warning.
        /// </summary>
        private async Task LoadAvailableInstructorsAsync(Trip trip)
        {
            var instructors = await GetAvailableInstructorsAsync(trip);

            var items = instructors.Select(i => new
            {
                i.InstructorId,
                Name = i.FirstName + " " + i.LastName + (i.IsLeadInstructor ? " (Lead Instructor)" : "")
            });

            InstructorItems = new SelectList(items, "InstructorId", "Name");
        }
    }
}
