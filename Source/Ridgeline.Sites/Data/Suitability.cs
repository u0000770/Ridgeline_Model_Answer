using System.ComponentModel.DataAnnotations;

namespace Ridgeline.Sites.Data
{
    /// <summary>
    /// Link (join) table that records which activity types can take place at
    /// which sites. For example "Lakemere Water is suitable for Kayaking".
    /// </summary>
    /// <remarks>
    /// The primary key is the combination of <see cref="ActivityTypeId"/> and
    /// <see cref="SiteCode"/> (a composite key). Composite keys cannot be set
    /// with attributes, so the key is defined with the Fluent API in
    /// <see cref="SitesDbContext.OnModelCreating"/>.
    /// </remarks>
    public class Suitability
    {
        /// <summary>
        /// Foreign key to <see cref="Data.ActivityType"/> (part of the composite key).
        /// </summary>
        [MinLength(3), MaxLength(3)]
        public string ActivityTypeId { get; set; } = string.Empty;

        /// <summary>
        /// Navigation property to the activity type.
        /// </summary>
        public ActivityType? ActivityType { get; set; }

        /// <summary>
        /// Foreign key to <see cref="Data.Site"/> (part of the composite key).
        /// </summary>
        [MinLength(5), MaxLength(5)]
        public string SiteCode { get; set; } = string.Empty;

        /// <summary>
        /// Navigation property to the site.
        /// </summary>
        public Site? Site { get; set; }
    }
}
