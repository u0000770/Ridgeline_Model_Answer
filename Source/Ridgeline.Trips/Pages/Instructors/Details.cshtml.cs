using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Trips.Data;

namespace Ridgeline.Trips.Pages.Instructors
{
    /// <summary>
    /// Shows one instructor and the trips they are assigned to.
    /// </summary>
    public class DetailsModel : PageModel
    {
        private readonly TripsDbContext _context;

        /// <summary>
        /// The DbContext is supplied by Dependency Injection.
        /// </summary>
        public DetailsModel(TripsDbContext context)
        {
            _context = context;
        }

        /// <summary>The instructor, with their assignments (and each assignment's trip) loaded.</summary>
        public Instructor Instructor { get; set; } = default!;

        /// <summary>
        /// Handles GET requests: loads the instructor and their trips.
        /// </summary>
        /// <param name="id">The instructor id from the URL.</param>
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var instructor = await _context.Instructors
                                           .Include(i => i.Assignments!)
                                           .ThenInclude(a => a.Trip)
                                           .FirstOrDefaultAsync(i => i.InstructorId == id);
            if (instructor == null)
            {
                return NotFound();
            }

            Instructor = instructor;
            return Page();
        }
    }
}
