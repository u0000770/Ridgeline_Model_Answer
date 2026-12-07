using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Sites.Data;
using Ridgeline.Sites.Dtos;

namespace Ridgeline.Sites.Controllers
{
    /// <summary>
    /// Searches for sites that are suitable for an activity and free on a date
    /// (or within a range of dates).
    /// Route: api/Availability
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AvailabilityController : ControllerBase
    {
        private readonly SitesDbContext _context;

        /// <summary>
        /// The DbContext is supplied by Dependency Injection.
        /// </summary>
        public AvailabilityController(SitesDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// GET: api/Availability?activityType=KAY&amp;beginDate=2027-01-01&amp;endDate=2027-01-31
        /// Returns every free site/date that is suitable for the activity type.
        /// </summary>
        /// <param name="activityType">Three-letter activity code (required).</param>
        /// <param name="beginDate">First date to search (required).</param>
        /// <param name="endDate">Last date to search. If left out, only <paramref name="beginDate"/> is searched.</param>
        /// <returns>200 OK with a (possibly empty) list of <see cref="AvailabilityDto"/>.</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AvailabilityDto>>> GetAvailability(
            [FromQuery, Required, MinLength(3), MaxLength(3)] string activityType,
            [FromQuery, Required] DateTime beginDate,
            [FromQuery] DateTime? endDate = null)
        {
            // A single-day search if no end date was given
            var lastDate = (endDate ?? beginDate).Date;

            var availability = await _context.Availabilities
                // Load the site so its name, description and capacity can be returned
                .Include(a => a.Site)
                // Free dates only: no permit has been issued for them yet
                .Where(a => a.Permit == null)
                // Within the requested date range (inclusive)
                .Where(a => a.Date >= beginDate.Date && a.Date <= lastDate)
                // Only sites that are suitable for the requested activity type
                .Where(a => a.Site!.SuitableActivityTypes!.Any(s => s.ActivityTypeId == activityType))
                .OrderBy(a => a.Date)
                .ThenBy(a => a.SiteCode)
                .ToListAsync();

            return availability.Select(AvailabilityDto.FromModel).ToList();
        }
    }
}
