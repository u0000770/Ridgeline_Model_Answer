using System.ComponentModel.DataAnnotations;

namespace Ridgeline.Sites.Dtos
{
    /// <summary>
    /// Request body for POST api/Permits - asks for a site to be reserved on a date.
    /// </summary>
    public class PermitPostDto
    {
        /// <summary>The date of the trip (only the date part is used).</summary>
        [Required, DataType(DataType.Date)]
        public DateTime TripDate { get; set; }

        /// <summary>The five-letter code of the site to reserve.</summary>
        [Required, MinLength(5), MaxLength(5)]
        public string SiteCode { get; set; } = string.Empty;
    }
}
