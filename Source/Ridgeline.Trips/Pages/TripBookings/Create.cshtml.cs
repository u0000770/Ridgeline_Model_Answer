using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Trips.Data;

namespace Ridgeline.Trips.Pages.TripBookings
{
    /// <summary>
    /// Books a participant onto a trip (based on the scaffolded Create page).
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

        /// <summary>The new booking (bound to the form: TripId and ParticipantId).</summary>
        [BindProperty]
        public TripBooking TripBooking { get; set; } = default!;

        /// <summary>The trip being booked (shown in the page heading).</summary>
        public Trip Trip { get; set; } = default!;

        /// <summary>The options for the participant drop down.</summary>
        public SelectList ParticipantItems { get; set; } = default!;

        /// <summary>
        /// Handles GET requests: shows the booking form.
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
            TripBooking = new TripBooking { TripId = trip.TripId };
            await LoadParticipantsAsync(trip.TripId);
            return Page();
        }

        /// <summary>
        /// Handles POST requests: checks the booking and saves it.
        /// </summary>
        public async Task<IActionResult> OnPostAsync()
        {
            var trip = await _context.Trips.FirstOrDefaultAsync(t => t.TripId == TripBooking.TripId);
            if (trip == null)
            {
                return NotFound();
            }

            Trip = trip;

            // The participant must exist and must not already be booked on this trip
            if (!await _context.Participants.AnyAsync(p => p.ParticipantId == TripBooking.ParticipantId))
            {
                ModelState.AddModelError("TripBooking.ParticipantId", "Please select a participant.");
            }
            else if (await _context.TripBookings.AnyAsync(tb => tb.TripId == TripBooking.TripId
                                                             && tb.ParticipantId == TripBooking.ParticipantId))
            {
                ModelState.AddModelError("TripBooking.ParticipantId", "The participant is already booked on this trip.");
            }

            if (!ModelState.IsValid)
            {
                await LoadParticipantsAsync(trip.TripId);
                return Page();
            }

            _context.TripBookings.Add(TripBooking);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index", new { tripId = TripBooking.TripId });
        }

        /// <summary>
        /// Fills the drop down with the participants who are NOT already booked
        /// on the trip, shown as "First Last".
        /// </summary>
        private async Task LoadParticipantsAsync(int tripId)
        {
            var participants = await _context.Participants
                                             .Where(p => !p.TripBookings!.Any(tb => tb.TripId == tripId))
                                             .OrderBy(p => p.LastName)
                                             .Select(p => new { p.ParticipantId, Name = p.FirstName + " " + p.LastName })
                                             .ToListAsync();

            // SelectList(items, value field, text field)
            ParticipantItems = new SelectList(participants, "ParticipantId", "Name");
        }
    }
}
