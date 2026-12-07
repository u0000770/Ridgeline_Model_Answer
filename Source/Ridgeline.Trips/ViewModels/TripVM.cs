using System.ComponentModel.DataAnnotations;
using Ridgeline.Trips.Data;

namespace Ridgeline.Trips.ViewModels
{
    /// <summary>
    /// A summary of one trip, shaped for display: names instead of codes,
    /// counts instead of lists, and the instructor safety warnings.
    /// Used by the trip list, the trip details page and the assignments page.
    /// </summary>
    /// <remarks>
    /// The warning rules live here, in one place, so every page that shows
    /// them always agrees. They are simple presentation rules, so a separate
    /// "business service" class would add complexity for little benefit.
    /// </remarks>
    public class TripVM
    {
        /// <summary>
        /// The safety ratio: one instructor is needed for every this-many
        /// participants (so 9 participants need 2 instructors).
        /// </summary>
        public const int ParticipantsPerInstructor = 8;

        /// <summary>The trip's id.</summary>
        public int TripId { get; set; }

        /// <summary>The trip's title.</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>The trip's date.</summary>
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        /// <summary>The three-letter activity code, for example "KAY".</summary>
        public string ActivityTypeId { get; set; } = string.Empty;

        /// <summary>
        /// The activity's name, for example "Kayaking". Starts as the code and is
        /// replaced with the title from the Sites service if it can be reached.
        /// </summary>
        [Display(Name = "Activity")]
        public string ActivityTitle { get; set; } = string.Empty;

        /// <summary>The permit reference, or null if no site is reserved.</summary>
        public string? PermitReference { get; set; }

        /// <summary>
        /// The reserved site's name. Filled in from the Sites service by the page.
        /// </summary>
        [Display(Name = "Site")]
        public string SiteName { get; set; } = "Not booked";

        /// <summary>How many participants are booked.</summary>
        [Display(Name = "Participants")]
        public int ParticipantCount { get; set; }

        /// <summary>How many instructors are assigned.</summary>
        [Display(Name = "Instructors")]
        public int InstructorCount { get; set; }

        /// <summary>True if at least one assigned instructor is a lead instructor.</summary>
        public bool HasLeadInstructor { get; set; }

        // ----- Warnings (read-only, calculated from the values above) -----

        /// <summary>
        /// Warning: nobody on the trip is qualified to be in charge.
        /// </summary>
        public bool NoLeadInstructorWarning => !HasLeadInstructor;

        /// <summary>
        /// Warning: fewer than one instructor per <see cref="ParticipantsPerInstructor"/>
        /// participants. For example 9 participants with 1 instructor: 1 x 8 = 8 &lt; 9.
        /// </summary>
        public bool InstructorRatioWarning => InstructorCount * ParticipantsPerInstructor < ParticipantCount;

        /// <summary>True if the trip is today or in the future.</summary>
        public bool IsUpcoming => Date >= DateTime.Today;

        /// <summary>
        /// Builds a view model from a trip entity. The trip's
        /// <see cref="Trip.TripBookings"/> and <see cref="Trip.Assignments"/>
        /// (with each assignment's <see cref="Assignment.Instructor"/>) must have
        /// been loaded with Include/ThenInclude for the counts to be correct.
        /// </summary>
        public static TripVM FromTrip(Trip trip)
        {
            return new TripVM
            {
                TripId = trip.TripId,
                Title = trip.Title,
                Date = trip.Date,
                ActivityTypeId = trip.ActivityTypeId,
                ActivityTitle = trip.ActivityTypeId,   // replaced later with the real title
                PermitReference = trip.PermitReference,
                ParticipantCount = trip.TripBookings?.Count ?? 0,
                InstructorCount = trip.Assignments?.Count ?? 0,
                HasLeadInstructor = trip.Assignments?.Any(a => a.Instructor != null
                                                            && a.Instructor.IsLeadInstructor) ?? false
            };
        }
    }
}
