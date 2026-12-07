using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ridgeline.KitHire.Data;
using Ridgeline.KitHire.Dtos;

namespace Ridgeline.KitHire.Controllers
{
    /// <summary>
    /// CRUD for kit packs, plus two named actions to add an item to, or
    /// remove an item from, a pack.
    /// Route: api/KitPacks
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class KitPacksController : ControllerBase
    {
        private readonly KitHireDbContext _context;

        /// <summary>
        /// The DbContext is supplied by Dependency Injection.
        /// </summary>
        public KitPacksController(KitHireDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// GET: api/KitPacks
        /// Returns every pack, each with the list of items it contains.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<KitPackDto>>> GetKitPacks()
        {
            var kitPacks = await _context.KitPacks
                                         // Load the link rows, then each link row's item
                                         .Include(p => p.PackKitItems!)
                                         .ThenInclude(pk => pk.KitItem)
                                         .OrderBy(p => p.PackName)
                                         .ToListAsync();

            return kitPacks.Select(KitPackDto.FromModel).ToList();
        }

        /// <summary>
        /// GET: api/KitPacks/5
        /// Returns one pack with its items, or 404 Not Found.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<KitPackDto>> GetKitPack(int id)
        {
            var kitPack = await _context.KitPacks
                                        .Include(p => p.PackKitItems!)
                                        .ThenInclude(pk => pk.KitItem)
                                        .FirstOrDefaultAsync(p => p.KitPackId == id);
            if (kitPack == null)
            {
                return NotFound();
            }

            return KitPackDto.FromModel(kitPack);
        }

        /// <summary>
        /// POST: api/KitPacks
        /// Creates a new, empty pack. Items are added with AddKitItem.
        /// </summary>
        /// <returns>201 Created with the new pack.</returns>
        [HttpPost]
        public async Task<ActionResult<KitPackDto>> PostKitPack(KitPackDto request)
        {
            var kitPack = new KitPack { PackName = request.PackName };

            _context.KitPacks.Add(kitPack);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetKitPack), new { id = kitPack.KitPackId }, KitPackDto.FromModel(kitPack));
        }

        /// <summary>
        /// PUT: api/KitPacks/5
        /// Renames a pack. (The item list in the body is ignored.)
        /// </summary>
        /// <returns>204 No Content, 400 Bad Request or 404 Not Found.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutKitPack(int id, KitPackDto request)
        {
            if (id != request.KitPackId)
            {
                return BadRequest("The id in the URL does not match the id in the body.");
            }

            var kitPack = await _context.KitPacks.FindAsync(id);
            if (kitPack == null)
            {
                return NotFound();
            }

            kitPack.PackName = request.PackName;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// DELETE: api/KitPacks/5
        /// Deletes a pack, but only if no kit bookings use it.
        /// </summary>
        /// <returns>204 No Content, 400 Bad Request (pack in use) or 404 Not Found.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteKitPack(int id)
        {
            var kitPack = await _context.KitPacks.FindAsync(id);
            if (kitPack == null)
            {
                return NotFound();
            }

            // Check the business rule first so the client gets a helpful message
            // (the database would also refuse, because of DeleteBehavior.Restrict)
            if (await _context.KitBookings.AnyAsync(b => b.KitPackId == id))
            {
                return BadRequest("The pack has kit bookings and cannot be deleted.");
            }

            _context.KitPacks.Remove(kitPack);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// POST: api/KitPacks/AddKitItem
        /// Adds an existing item to an existing pack.
        /// Body: { "kitPackId": 1, "kitItemId": 6 }
        /// </summary>
        /// <returns>
        /// 200 OK, 404 Not Found (pack or item does not exist) or
        /// 400 Bad Request (item already in the pack).
        /// </returns>
        [HttpPost("AddKitItem")]
        public async Task<IActionResult> AddKitItem(PackKitItemDto request)
        {
            // Both the pack and the item must exist
            var packExists = await _context.KitPacks.AnyAsync(p => p.KitPackId == request.KitPackId);
            var itemExists = await _context.KitItems.AnyAsync(i => i.KitItemId == request.KitItemId);
            if (!packExists || !itemExists)
            {
                return NotFound();
            }

            // The composite key means an item can only be in a pack once
            var alreadyInPack = await _context.PackKitItems.AnyAsync(pk => pk.KitPackId == request.KitPackId
                                                                        && pk.KitItemId == request.KitItemId);
            if (alreadyInPack)
            {
                return BadRequest("The item is already in the pack.");
            }

            _context.PackKitItems.Add(new PackKitItem
            {
                KitPackId = request.KitPackId,
                KitItemId = request.KitItemId
            });
            await _context.SaveChangesAsync();

            return Ok(request);
        }

        /// <summary>
        /// DELETE: api/KitPacks/RemoveKitItem?kitPackId=1&amp;kitItemId=6
        /// Removes an item from a pack (the item itself is not deleted).
        /// </summary>
        /// <returns>204 No Content or 404 Not Found.</returns>
        [HttpDelete("RemoveKitItem")]
        public async Task<IActionResult> RemoveKitItem(int kitPackId, int kitItemId)
        {
            var packKitItem = await _context.PackKitItems
                                            .FirstOrDefaultAsync(pk => pk.KitPackId == kitPackId
                                                                    && pk.KitItemId == kitItemId);
            if (packKitItem == null)
            {
                return NotFound();
            }

            _context.PackKitItems.Remove(packKitItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
