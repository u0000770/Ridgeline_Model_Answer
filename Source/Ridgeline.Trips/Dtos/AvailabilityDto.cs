using System.ComponentModel.DataAnnotations;

namespace Ridgeline.Trips.Dtos
{
    /// <summary>
    /// A site that is free on a date, returned by the Ridgeline.Sites service
    /// (GET api/Availability).
    /// </summary>
    /// <remarks>
    /// The Display/DisplayFormat attributes control how the values appear when
    /// shown with Html.DisplayNameFor / Html.DisplayFor on the Razor pages.
    /// </remarks>
    public class AvailabilityDto
    {
        /// <summary>Five-letter site code, used when requesting a permit.</summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>Display name of the site.</summary>
        [Display(Name = "Site")]
        public string Name { get; set; } = string.Empty;

        /// <summary>Short description of the site.</summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>Maximum number of people the site can hold.</summary>
        public int Capacity { get; set; }

        /// <summary>The date the site is free.</summary>
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        /// <summary>The fee for the day, shown as currency (e.g. £120.00).</summary>
        [Display(Name = "Daily Fee")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public double DailyFee { get; set; }
    }
}
