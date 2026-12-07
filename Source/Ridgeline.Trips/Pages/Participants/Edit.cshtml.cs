using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Trips.Data;

namespace Ridgeline.Trips.Pages.Participants
{
    /// <summary>
    /// Edits a participant's name and email (based on the scaffolded Edit page).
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

        /// <summary>The participant being edited (bound to the form).</summary>
        [BindProperty]
        public Participant Participant { get; set; } = default!;

        /// <summary>
        /// Handles GET requests: loads the participant to show in the form.
        /// </summary>
        /// <param name="id">The participant id from the URL.</param>
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var participant = await _context.Participants.FirstOrDefaultAsync(p => p.ParticipantId == id);
            if (participant == null)
            {
                return NotFound();
            }

            Participant = participant;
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

            // Load the stored participant and copy across the editable fields
            var participant = await _context.Participants.FirstOrDefaultAsync(p => p.ParticipantId == Participant.ParticipantId);
            if (participant == null)
            {
                return NotFound();
            }

            participant.FirstName = Participant.FirstName;
            participant.LastName = Participant.LastName;
            participant.Email = Participant.Email;
            await _context.SaveChangesAsync();

            TempData["Message"] = $"Participant {participant.FirstName} {participant.LastName} updated.";
            return RedirectToPage("./Index");
        }
    }
}
