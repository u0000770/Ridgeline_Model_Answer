using Ridgeline.Sites.Data;

namespace Ridgeline.Sites.Dtos
{
    /// <summary>
    /// DTO for a permit, returned by GET, POST and DELETE on api/Permits.
    /// </summary>
    public class PermitGetDto
    {
        /// <summary>The permit reference, for example "LKMER20270115".</summary>
        public string Reference { get; set; } = string.Empty;

        /// <summary>The date the site is reserved for.</summary>
        public DateTime TripDate { get; set; }

        /// <summary>The code of the reserved site.</summary>
        public string SiteCode { get; set; } = string.Empty;

        /// <summary>When the permit was issued.</summary>
        public DateTime WhenIssued { get; set; }

        /// <summary>Details of the reserved site.</summary>
        public SiteDto? Site { get; set; }

        /// <summary>
        /// Maps a <see cref="Permit"/> (and its <see cref="Data.Site"/>) to a DTO.
        /// </summary>
        /// <param name="permit">The permit entity.</param>
        /// <param name="site">The site the permit is for (may be null if not found).</param>
        public static PermitGetDto FromModel(Permit permit, Site? site)
        {
            return new PermitGetDto
            {
                Reference = permit.Reference,
                TripDate = permit.TripDate,
                SiteCode = permit.SiteCode,
                WhenIssued = permit.WhenIssued,
                Site = site == null ? null : SiteDto.FromModel(site)
            };
        }
    }
}
