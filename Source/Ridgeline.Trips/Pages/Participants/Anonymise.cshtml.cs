using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Trips.Data;

namespace Ridgeline.Trips.Pages.Participants
{
    /// <summary>
    /// Permanently removes a participant's personal data (based on the
    /// scaffolded Delete page). Only senior instructors and managers can use it.
    /// </summary>
    /// <remarks>
    /// The participant row is KEPT, with its name and email replaced by
    /// meaningless values (pseudonymisation). This meets the GDPR "right to
    /// erasure" for the personal data while keeping the trip numbers and
    /// attendance records correct. Deleting the row instead would also delete
    /// the bookings and change the history of past trips.
    /// </remarks>
    [Authorize(Roles = Roles.ManagerOrSeniorInstructor)]
    public class AnonymiseModel : PageModel
    {
        private readonly TripsDbContext _context;

        /// <summary>
        /// The DbContext is supplied by Dependency Injection.
        /// </summary>
        public AnonymiseModel(TripsDbContext context)
        {
            _context = context;
        }

        /// <summary>The participant to anonymise (shown on the confirmation page).</summary>
        public Participant Participant { get; set; } = default!;

        /// <summary>
        /// Handles GET requests: shows the "are you sure?" page.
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
        /// Handles POST requests: replaces the personal data. This cannot be undone.
        /// </summary>
        /// <param name="id">The participant id from the URL.</param>
        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var participant = await _context.Participants.FindAsync(id);
            if (participant == null)
            {
                return NotFound();
            }

            // A random token that has no link to the original data, so the
            // change cannot be reversed. ("N" format = 32 hex digits, no dashes.)
            var token = Guid.NewGuid().ToString("N")[..8];

            participant.FirstName = "Anonymised";
            participant.LastName = token;
            // .invalid is a reserved top-level domain, so this can never be a real address
            participant.Email = $"anonymised-{token}@anonymised.invalid";

            await _context.SaveChangesAsync();

            TempData["Message"] = "The participant's personal data has been anonymised.";
            return RedirectToPage("./Index");
        }
    }
}
