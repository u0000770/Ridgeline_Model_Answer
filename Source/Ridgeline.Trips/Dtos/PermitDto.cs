namespace Ridgeline.Trips.Dtos
{
    /// <summary>
    /// A permit (site reservation) returned by the Ridgeline.Sites service
    /// from GET, POST and DELETE on api/Permits.
    /// </summary>
    public class PermitDto
    {
        /// <summary>The permit reference, for example "RAVNC20270115".</summary>
        public string Reference { get; set; } = string.Empty;

        /// <summary>The date the site is reserved for.</summary>
        public DateTime TripDate { get; set; }

        /// <summary>The code of the reserved site.</summary>
        public string SiteCode { get; set; } = string.Empty;

        /// <summary>When the permit was issued.</summary>
        public DateTime WhenIssued { get; set; }

        /// <summary>Details of the reserved site.</summary>
        public SiteDto? Site { get; set; }
    }

    /// <summary>
    /// The site details nested inside a <see cref="PermitDto"/>.
    /// </summary>
    public class SiteDto
    {
        /// <summary>Five-letter site code.</summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>Display name of the site.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Short description of the site.</summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>Maximum number of people the site can hold.</summary>
        public int Capacity { get; set; }
    }

    /// <summary>
    /// Request body sent to POST api/Permits to reserve a site on a date.
    /// </summary>
    public class PermitPostDto
    {
        /// <summary>The date of the trip.</summary>
        public DateTime TripDate { get; set; }

        /// <summary>The code of the site to reserve.</summary>
        public string SiteCode { get; set; } = string.Empty;
    }
}
