using System.ComponentModel.DataAnnotations;

namespace Ridgeline.Sites.Data
{
    /// <summary>
    /// A type of outdoor activity that Ridgeline Adventures runs, for example
    /// Kayaking or Rock Climbing.
    /// </summary>
    /// <remarks>
    /// The three-letter <see cref="Id"/> (for example "KAY") is the value the
    /// Ridgeline.Trips application stores on each trip. It is the "shared
    /// language" between the two services, so there is no foreign key across
    /// the two databases - just this agreed code.
    /// </remarks>
    public class ActivityType
    {
        /// <summary>
        /// Three-letter activity code, for example "KAY". This is the primary key.
        /// </summary>
        [Key, MinLength(3), MaxLength(3)]
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Human-readable name shown to users, for example "Kayaking".
        /// </summary>
        [Required, MaxLength(50)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Navigation property: the sites where this activity can take place.
        /// This is one side of a many-to-many relationship that goes through
        /// the <see cref="Suitability"/> link table.
        /// </summary>
        public List<Suitability>? SuitableSites { get; set; }
    }
}
