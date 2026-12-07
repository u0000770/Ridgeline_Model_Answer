using System.ComponentModel.DataAnnotations;
using Ridgeline.KitHire.Data;

namespace Ridgeline.KitHire.Dtos
{
    /// <summary>
    /// DTO for a kit booking. Used for both requests (POST/PUT) and responses.
    /// </summary>
    public class KitBookingDto
    {
        /// <summary>The booking's id. Ignored when creating a new booking.</summary>
        public int KitBookingId { get; set; }

        /// <summary>The id of the trip in Ridgeline.Trips the booking is for.</summary>
        [Required]
        public int ClientReferenceId { get; set; }

        /// <summary>How many people need a pack (at least 1).</summary>
        [Range(1, int.MaxValue)]
        public int NumberOfParticipants { get; set; }

        /// <summary>The id of the pack being hired.</summary>
        [Required]
        public int KitPackId { get; set; }

        /// <summary>
        /// Maps a <see cref="KitBooking"/> entity to a DTO.
        /// </summary>
        public static KitBookingDto FromModel(KitBooking kitBooking)
        {
            return new KitBookingDto
            {
                KitBookingId = kitBooking.KitBookingId,
                ClientReferenceId = kitBooking.ClientReferenceId,
                NumberOfParticipants = kitBooking.NumberOfParticipants,
                KitPackId = kitBooking.KitPackId
            };
        }
    }
}
