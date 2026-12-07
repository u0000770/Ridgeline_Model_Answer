using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Sites.Data;
using Ridgeline.Sites.Dtos;

namespace Ridgeline.Sites.Controllers
{
    /// <summary>
    /// Read-only list of the activity types Ridgeline runs.
    /// Route: api/ActivityTypes
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ActivityTypesController : ControllerBase
    {
        private readonly SitesDbContext _context;

        /// <summary>
        /// The DbContext is supplied by Dependency Injection (registered in Program.cs).
        /// </summary>
        public ActivityTypesController(SitesDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// GET: api/ActivityTypes
        /// Returns every activity type, in alphabetical order of title.
        /// </summary>
        /// <returns>200 OK with a list of <see cref="ActivityTypeDto"/>.</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActivityTypeDto>>> GetActivityTypes()
        {
            var activityTypes = await _context.ActivityTypes
                                              .OrderBy(a => a.Title)
                                              .ToListAsync();

            // Convert the entities to DTOs before returning them
            return activityTypes.Select(ActivityTypeDto.FromModel).ToList();
        }
    }
}
