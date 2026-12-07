using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ridgeline.Trips.Data;

namespace Ridgeline.Trips.Pages.Instructors
{
    /// <summary>
    /// Creates a new instructor (based on the scaffolded Create page).
    /// Only managers can use this page.
    /// </summary>
    [Authorize(Roles = Roles.Manager)]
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

        /// <summary>The new instructor (bound to the form).</summary>
        [BindProperty]
        public Instructor Instructor { get; set; } = default!;

        /// <summary>
        /// Handles GET requests: shows the empty form.
        /// </summary>
        public IActionResult OnGet()
        {
            return Page();
        }

        /// <summary>
        /// Handles POST requests: validates and saves the new instructor.
        /// </summary>
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Instructors.Add(Instructor);
            await _context.SaveChangesAsync();

            TempData["Message"] = $"Instructor {Instructor.FirstName} {Instructor.LastName} created.";
            return RedirectToPage("./Index");
        }
    }
}
