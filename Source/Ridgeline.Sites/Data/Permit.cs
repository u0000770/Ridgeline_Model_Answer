using System.ComponentModel.DataAnnotations;

namespace Ridgeline.Sites.Data
{
    /// <summary>
    /// A permit reserves one site on one date for a Ridgeline trip.
    /// This is the equivalent of a Reservation in the Apex.Venues service.
    /// </summary>
    /// <remarks>
    /// The Trips application only stores the <see cref="Reference"/>; it asks
    /// this service for the rest of the details when it needs them.
    /// </remarks>
    public class Permit
    {
        /// <summary>
        /// Unique permit reference made from the site code and the date,
        /// for example "LKMER20270115" (5 + 8 = 13 characters). Primary key.
        /// </summary>
        [Key, MinLength(13), MaxLength(13)]
        public string Reference { get; set; } = string.Empty;

        /// <summary>
        /// The date of the trip the site is reserved for.
        /// Together with <see cref="SiteCode"/> this is the foreign key to
        /// <see cref="Data.Availability"/> (configured in the DbContext).
        /// </summary>
        [DataType(DataType.Date)]
        public DateTime TripDate { get; set; }

        /// <summary>
        /// The code of the reserved site.
        /// </summary>
        [Required, MinLength(5), MaxLength(5)]
        public string SiteCode { get; set; } = string.Empty;

        /// <summary>
        /// Navigation property to the availability (site + date) this permit uses.
        /// </summary>
        public Availability? Availability { get; set; }

        /// <summary>
        /// When the permit was issued (date and time).
        /// </summary>
        public DateTime WhenIssued { get; set; }
    }
}
