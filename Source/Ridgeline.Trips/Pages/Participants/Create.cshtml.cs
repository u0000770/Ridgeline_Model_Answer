using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ridgeline.Trips.Data;

namespace Ridgeline.Trips.Pages.Participants
{
    /// <summary>
    /// Creates a new participant (based on the scaffolded Create page).
    /// </summary>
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

        /// <summary>The new participant (bound to the form).</summary>
        [BindProperty]
        public Participant Participant { get; set; } = default!;

        /// <summary>
        /// Handles GET requests: shows the empty form.
        /// </summary>
        public IActionResult OnGet()
        {
            return Page();
        }

        /// <summary>
        /// Handles POST requests: validates and saves the new participant.
        /// </summary>
        public async Task<IActionResult> OnPostAsync()
        {
            // The data annotations on Participant ([Required], [EmailAddress], ...)
            // are checked during model binding; the results are in ModelState
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Participants.Add(Participant);
            await _context.SaveChangesAsync();

            TempData["Message"] = $"Participant {Participant.FirstName} {Participant.LastName} created.";
            return RedirectToPage("./Index");
        }
    }
}
