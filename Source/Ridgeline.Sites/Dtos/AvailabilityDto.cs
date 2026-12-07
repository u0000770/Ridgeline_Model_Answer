using Ridgeline.Sites.Data;

namespace Ridgeline.Sites.Dtos
{
    /// <summary>
    /// DTO for one free site on one date, returned by GET api/Availability.
    /// </summary>
    /// <remarks>
    /// The site details are "flattened" into the same object as the date and
    /// fee, so the caller can show a simple table without a second request.
    /// </remarks>
    public class AvailabilityDto
    {
        /// <summary>Five-letter site code - send this back when requesting a permit.</summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>Display name of the site.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Short description of the site.</summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>Maximum number of people the site can hold.</summary>
        public int Capacity { get; set; }

        /// <summary>The date the site is free.</summary>
        public DateTime Date { get; set; }

        /// <summary>The fee for using the site on that date.</summary>
        public double DailyFee { get; set; }

        /// <summary>
        /// Maps an <see cref="Availability"/> entity to a DTO. The availability's
        /// <see cref="Availability.Site"/> must have been loaded (with Include).
        /// </summary>
        public static AvailabilityDto FromModel(Availability availability)
        {
            return new AvailabilityDto
            {
                Code = availability.SiteCode,
                Name = availability.Site?.Name ?? string.Empty,
                Description = availability.Site?.Description ?? string.Empty,
                Capacity = availability.Site?.Capacity ?? 0,
                Date = availability.Date,
                DailyFee = availability.DailyFee
            };
        }
    }
}
