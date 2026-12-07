using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ridgeline.Sites.Data;
using Ridgeline.Sites.Dtos;

namespace Ridgeline.Sites.Controllers
{
    /// <summary>
    /// Issues, looks up and cancels permits (site reservations).
    /// Route: api/Permits
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class PermitsController : ControllerBase
    {
        private readonly SitesDbContext _context;

        /// <summary>
        /// The DbContext is supplied by Dependency Injection.
        /// </summary>
        public PermitsController(SitesDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// GET: api/Permits/LKMER20270115
        /// Returns one permit, including the details of its site.
        /// </summary>
        /// <param name="reference">The permit reference.</param>
        /// <returns>200 OK with the permit, or 404 Not Found.</returns>
        [HttpGet("{reference}")]
        public async Task<ActionResult<PermitGetDto>> GetPermit(string reference)
        {
            var permit = await _context.Permits.FindAsync(reference);
            if (permit == null)
            {
                return NotFound();
            }

            var site = await _context.Sites.FindAsync(permit.SiteCode);
            return PermitGetDto.FromModel(permit, site);
        }

        /// <summary>
        /// POST: api/Permits
        /// Reserves a site on a date by issuing a permit.
        /// Body: { "tripDate": "2027-01-15", "siteCode": "LKMER" }
        /// </summary>
        /// <param name="request">The site and date to reserve.</param>
        /// <returns>
        /// 201 Created with the new permit (and a Location header), or
        /// 400 Bad Request if the site is not available on that date.
        /// </returns>
        [HttpPost]
        public async Task<ActionResult<PermitGetDto>> CreatePermit(PermitPostDto request)
        {
            // [ApiController] has already checked the model is valid, so we only
            // need to check the business rule: the site must be free on that date.
            var tripDate = request.TripDate.Date;

            var availability = await _context.Availabilities
                                             .Include(a => a.Permit)
                                             .Include(a => a.Site)
                                             .FirstOrDefaultAsync(a => a.Date == tripDate
                                                                    && a.SiteCode == request.SiteCode);

            if (availability == null || availability.Permit != null)
            {
                return BadRequest("The site is not available on the requested date.");
            }

            // The reference is the site code followed by the date, e.g. LKMER20270115
            var permit = new Permit
            {
                Reference = $"{availability.SiteCode}{availability.Date:yyyyMMdd}",
                TripDate = availability.Date,
                SiteCode = availability.SiteCode,
                WhenIssued = DateTime.Now
            };

            _context.Permits.Add(permit);
            await _context.SaveChangesAsync();

            // 201 Created, with a Location header pointing at GET api/Permits/{reference}
            return CreatedAtAction(nameof(GetPermit),
                                   new { reference = permit.Reference },
                                   PermitGetDto.FromModel(permit, availability.Site));
        }

        /// <summary>
        /// DELETE: api/Permits/LKMER20270115
        /// Cancels a permit, which frees the site on that date again.
        /// </summary>
        /// <param name="reference">The permit reference.</param>
        /// <returns>200 OK with the cancelled permit, or 404 Not Found.</returns>
        [HttpDelete("{reference}")]
        public async Task<ActionResult<PermitGetDto>> DeletePermit(string reference)
        {
            var permit = await _context.Permits.FindAsync(reference);
            if (permit == null)
            {
                return NotFound();
            }

            var site = await _context.Sites.FindAsync(permit.SiteCode);

            _context.Permits.Remove(permit);
            await _context.SaveChangesAsync();

            return PermitGetDto.FromModel(permit, site);
        }
    }
}
