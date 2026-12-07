using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Trips.Data;

namespace Ridgeline.Trips.Pages.Instructors
{
    /// <summary>
    /// Edits an instructor's details (based on the scaffolded Edit page).
    /// Only managers can use this page.
    /// </summary>
    [Authorize(Roles = Roles.Manager)]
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

        /// <summary>The instructor being edited (bound to the form).</summary>
        [BindProperty]
        public Instructor Instructor { get; set; } = default!;

        /// <summary>
        /// Handles GET requests: loads the instructor to show in the form.
        /// </summary>
        /// <param name="id">The instructor id from the URL.</param>
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var instructor = await _context.Instructors.FirstOrDefaultAsync(i => i.InstructorId == id);
            if (instructor == null)
            {
                return NotFound();
            }

            Instructor = instructor;
            return Page();
        }

        /// <summary>
        /// Handles POST requests: validates and saves the changes.
        /// </summary>
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Load the stored instructor and copy across the editable fields
            var instructor = await _context.Instructors.FirstOrDefaultAsync(i => i.InstructorId == Instructor.InstructorId);
            if (instructor == null)
            {
                return NotFound();
            }

            instructor.FirstName = Instructor.FirstName;
            instructor.LastName = Instructor.LastName;
            instructor.IsLeadInstructor = Instructor.IsLeadInstructor;
            await _context.SaveChangesAsync();

            TempData["Message"] = $"Instructor {instructor.FirstName} {instructor.LastName} updated.";
            return RedirectToPage("./Index");
        }
    }
}
