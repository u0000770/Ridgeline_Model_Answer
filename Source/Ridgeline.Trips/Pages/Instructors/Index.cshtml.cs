using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Trips.Data;

namespace Ridgeline.Trips.Pages.Instructors
{
    /// <summary>
    /// Lists every instructor (based on the scaffolded List page).
    /// Any logged-in user can see the list; only managers see the Create/Edit links.
    /// </summary>
    public class IndexModel : PageModel
    {
        private readonly TripsDbContext _context;

        /// <summary>
        /// The DbContext is supplied by Dependency Injection.
        /// </summary>
        public IndexModel(TripsDbContext context)
        {
            _context = context;
        }

        /// <summary>The instructors to show.</summary>
        public IList<Instructor> Instructors { get; set; } = [];

        /// <summary>
        /// Handles GET requests: loads the instructors in surname order.
        /// </summary>
        public async Task OnGetAsync()
        {
            Instructors = await _context.Instructors
                                        .OrderBy(i => i.LastName)
                                        .ThenBy(i => i.FirstName)
                                        .ToListAsync();
        }
    }
}
