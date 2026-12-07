using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Trips.Data;

namespace Ridgeline.Trips.Pages.Participants
{
    /// <summary>
    /// Lists every participant (based on the scaffolded List page).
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

        /// <summary>The participants to show.</summary>
        public IList<Participant> Participants { get; set; } = [];

        /// <summary>
        /// Handles GET requests: loads the participants in surname order.
        /// </summary>
        public async Task OnGetAsync()
        {
            Participants = await _context.Participants
                                         .OrderBy(p => p.LastName)
                                         .ThenBy(p => p.FirstName)
                                         .ToListAsync();
        }
    }
}
