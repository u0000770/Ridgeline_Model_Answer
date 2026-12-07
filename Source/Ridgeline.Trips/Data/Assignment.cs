using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Ridgeline.Trips.Data
{
    /// <summary>
    /// Link (join) table between <see cref="Trip"/> and <see cref="Instructor"/>:
    /// one row means "this instructor is working on this trip".
    /// (The equivalent of a Staffing in Apex.Events.)
    /// </summary>
    /// <remarks>
    /// The primary key is the pair (<see cref="TripId"/>, <see cref="InstructorId"/>),
    /// defined with the Fluent API in <see cref="TripsDbContext.OnModelCreating"/>.
    /// </remarks>
    public class Assignment
    {
        /// <summary>Foreign key to the trip (part of the composite key).</summary>
        public int TripId { get; set; }

        /// <summary>Navigation property to the trip.</summary>
        [ValidateNever]
        public Trip? Trip { get; set; }

        /// <summary>Foreign key to the instructor (part of the composite key).</summary>
        public int InstructorId { get; set; }

        /// <summary>Navigation property to the instructor.</summary>
        [ValidateNever]
        public Instructor? Instructor { get; set; }
    }
}
