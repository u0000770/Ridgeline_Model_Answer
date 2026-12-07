using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Ridgeline.Trips.Data
{
    /// <summary>
    /// Link (join) table between <see cref="Trip"/> and <see cref="Participant"/>:
    /// one row means "this participant is booked on this trip".
    /// (The equivalent of a GuestBooking in Apex.Events.)
    /// </summary>
    /// <remarks>
    /// The primary key is the pair (<see cref="TripId"/>, <see cref="ParticipantId"/>),
    /// defined with the Fluent API in <see cref="TripsDbContext.OnModelCreating"/>.
    /// Unlike a plain link table it also carries extra data: <see cref="Attended"/>.
    /// </remarks>
    public class TripBooking
    {
        /// <summary>Foreign key to the trip (part of the composite key).</summary>
        public int TripId { get; set; }

        /// <summary>
        /// Navigation property to the trip. [ValidateNever] stops model validation
        /// complaining that it is empty when only the ids are posted from a form.
        /// </summary>
        [ValidateNever]
        public Trip? Trip { get; set; }

        /// <summary>Foreign key to the participant (part of the composite key).</summary>
        public int ParticipantId { get; set; }

        /// <summary>Navigation property to the participant.</summary>
        [ValidateNever]
        public Participant? Participant { get; set; }

        /// <summary>
        /// True once staff have registered that the participant turned up on the day.
        /// </summary>
        public bool Attended { get; set; }
    }
}
