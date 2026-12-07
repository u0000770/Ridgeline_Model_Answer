using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ridgeline.KitHire.Data;
using Ridgeline.KitHire.Dtos;

namespace Ridgeline.KitHire.Controllers
{
    /// <summary>
    /// CRUD for kit bookings (a pack hired for a number of people on a trip).
    /// Route: api/KitBookings
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class KitBookingsController : ControllerBase
    {
        private readonly KitHireDbContext _context;

        /// <summary>
        /// The DbContext is supplied by Dependency Injection.
        /// </summary>
        public KitBookingsController(KitHireDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// GET: api/KitBookings
        /// Returns every kit booking.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<KitBookingDto>>> GetKitBookings()
        {
            var kitBookings = await _context.KitBookings.ToListAsync();
            return kitBookings.Select(KitBookingDto.FromModel).ToList();
        }

        /// <summary>
        /// GET: api/KitBookings/5
        /// Returns one kit booking, or 404 Not Found.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<KitBookingDto>> GetKitBooking(int id)
        {
            var kitBooking = await _context.KitBookings.FindAsync(id);
            if (kitBooking == null)
            {
                return NotFound();
            }

            return KitBookingDto.FromModel(kitBooking);
        }

        /// <summary>
        /// POST: api/KitBookings
        /// Creates a kit booking. The response includes the new KitBookingId,
        /// which the client should keep to change or cancel the booking later.
        /// </summary>
        /// <returns>201 Created, or 400 Bad Request if the pack does not exist.</returns>
        [HttpPost]
        public async Task<ActionResult<KitBookingDto>> PostKitBooking(KitBookingDto request)
        {
            if (!await _context.KitPacks.AnyAsync(p => p.KitPackId == request.KitPackId))
            {
                return BadRequest("The kit pack does not exist.");
            }

            var kitBooking = new KitBooking
            {
                ClientReferenceId = request.ClientReferenceId,
                NumberOfParticipants = request.NumberOfParticipants,
                KitPackId = request.KitPackId
            };

            _context.KitBookings.Add(kitBooking);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetKitBooking), new { id = kitBooking.KitBookingId }, KitBookingDto.FromModel(kitBooking));
        }

        /// <summary>
        /// PUT: api/KitBookings/5
        /// Updates a kit booking (for example a change in numbers or pack).
        /// </summary>
        /// <returns>204 No Content, 400 Bad Request or 404 Not Found.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutKitBooking(int id, KitBookingDto request)
        {
            if (id != request.KitBookingId)
            {
                return BadRequest("The id in the URL does not match the id in the body.");
            }

            var kitBooking = await _context.KitBookings.FindAsync(id);
            if (kitBooking == null)
            {
                return NotFound();
            }

            if (!await _context.KitPacks.AnyAsync(p => p.KitPackId == request.KitPackId))
            {
                return BadRequest("The kit pack does not exist.");
            }

            kitBooking.ClientReferenceId = request.ClientReferenceId;
            kitBooking.NumberOfParticipants = request.NumberOfParticipants;
            kitBooking.KitPackId = request.KitPackId;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// DELETE: api/KitBookings/5
        /// Cancels (deletes) a kit booking.
        /// </summary>
        /// <returns>204 No Content or 404 Not Found.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteKitBooking(int id)
        {
            var kitBooking = await _context.KitBookings.FindAsync(id);
            if (kitBooking == null)
            {
                return NotFound();
            }

            _context.KitBookings.Remove(kitBooking);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
