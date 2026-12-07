using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ridgeline.KitHire.Data;
using Ridgeline.KitHire.Dtos;

namespace Ridgeline.KitHire.Controllers
{
    /// <summary>
    /// Create, read, update and delete (CRUD) for individual kit items.
    /// Route: api/KitItems
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class KitItemsController : ControllerBase
    {
        private readonly KitHireDbContext _context;

        /// <summary>
        /// The DbContext is supplied by Dependency Injection (registered in Program.cs).
        /// </summary>
        public KitItemsController(KitHireDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// GET: api/KitItems
        /// Returns every kit item.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<KitItemDto>>> GetKitItems()
        {
            var kitItems = await _context.KitItems
                                         .OrderBy(i => i.Description)
                                         .ToListAsync();

            return kitItems.Select(KitItemDto.FromModel).ToList();
        }

        /// <summary>
        /// GET: api/KitItems/5
        /// Returns one kit item, or 404 Not Found.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<KitItemDto>> GetKitItem(int id)
        {
            var kitItem = await _context.KitItems.FindAsync(id);
            if (kitItem == null)
            {
                return NotFound();
            }

            return KitItemDto.FromModel(kitItem);
        }

        /// <summary>
        /// POST: api/KitItems
        /// Creates a new kit item. The id in the request body is ignored.
        /// </summary>
        /// <returns>201 Created with the new item (including its new id).</returns>
        [HttpPost]
        public async Task<ActionResult<KitItemDto>> PostKitItem(KitItemDto request)
        {
            // Copy only the fields a client is allowed to set
            var kitItem = new KitItem
            {
                Description = request.Description,
                DailyHireCost = request.DailyHireCost
            };

            _context.KitItems.Add(kitItem);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetKitItem), new { id = kitItem.KitItemId }, KitItemDto.FromModel(kitItem));
        }

        /// <summary>
        /// PUT: api/KitItems/5
        /// Updates a kit item. The id in the URL must match the id in the body.
        /// </summary>
        /// <returns>204 No Content, 400 Bad Request or 404 Not Found.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutKitItem(int id, KitItemDto request)
        {
            if (id != request.KitItemId)
            {
                return BadRequest("The id in the URL does not match the id in the body.");
            }

            var kitItem = await _context.KitItems.FindAsync(id);
            if (kitItem == null)
            {
                return NotFound();
            }

            // Update the tracked entity - EF Core works out what has changed
            kitItem.Description = request.Description;
            kitItem.DailyHireCost = request.DailyHireCost;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// DELETE: api/KitItems/5
        /// Deletes a kit item. It is also removed from any packs it was in
        /// (the PackKitItem rows are deleted by the database's cascade delete).
        /// </summary>
        /// <returns>204 No Content or 404 Not Found.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteKitItem(int id)
        {
            var kitItem = await _context.KitItems.FindAsync(id);
            if (kitItem == null)
            {
                return NotFound();
            }

            _context.KitItems.Remove(kitItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
