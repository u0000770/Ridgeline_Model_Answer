using System.ComponentModel.DataAnnotations;

namespace Ridgeline.Sites.Data
{
    /// <summary>
    /// An outdoor location where Ridgeline can run trips, for example a lake,
    /// a crag or a cave system.
    /// </summary>
    public class Site
    {
        /// <summary>
        /// Five-letter site code, for example "LKMER". This is the primary key
        /// and also forms the first part of every permit reference.
        /// </summary>
        [Key, MinLength(5), MaxLength(5)]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Display name of the site, for example "Lakemere Water".
        /// </summary>
        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// A short description to help staff choose a suitable site.
        /// </summary>
        [Required]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// The maximum number of people (participants and instructors) the site
        /// can safely hold at one time. Must be at least 1.
        /// </summary>
        [Range(1, int.MaxValue)]
        public int Capacity { get; set; }

        /// <summary>
        /// Navigation property: the activity types this site is suitable for
        /// (the other side of the many-to-many relationship via <see cref="Suitability"/>).
        /// </summary>
        public List<Suitability>? SuitableActivityTypes { get; set; }

        /// <summary>
        /// Navigation property: the dates on which this site can be booked.
        /// </summary>
        public List<Availability>? AvailableDates { get; set; }
    }
}
