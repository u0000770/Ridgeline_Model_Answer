using System.ComponentModel.DataAnnotations;

namespace Ridgeline.Sites.Data
{
    /// <summary>
    /// A date on which a site can be booked, and how much it costs that day.
    /// </summary>
    /// <remarks>
    /// The primary key is the combination of <see cref="Date"/> and
    /// <see cref="SiteCode"/>, so each site appears at most once per date.
    /// A date is "free" while <see cref="Permit"/> is null and "taken" once a
    /// permit has been issued for it.
    /// </remarks>
    public class Availability
    {
        /// <summary>
        /// The calendar date the site is available (part of the composite key).
        /// Only the date part is used - the time is always midnight.
        /// </summary>
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        /// <summary>
        /// Foreign key to the <see cref="Data.Site"/> (part of the composite key).
        /// </summary>
        [MinLength(5), MaxLength(5)]
        public string SiteCode { get; set; } = string.Empty;

        /// <summary>
        /// Navigation property to the site.
        /// </summary>
        public Site? Site { get; set; }

        /// <summary>
        /// The fee charged for using the site for the whole day.
        /// </summary>
        [Range(0.0, double.MaxValue)]
        public double DailyFee { get; set; }

        /// <summary>
        /// Navigation property to the permit that has reserved this date,
        /// or null if the date is still free (a one-to-one relationship).
        /// </summary>
        public Permit? Permit { get; set; }
    }
}
