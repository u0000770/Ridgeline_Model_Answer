using System.ComponentModel.DataAnnotations;
using Ridgeline.KitHire.Data;

namespace Ridgeline.KitHire.Dtos
{
    /// <summary>
    /// Data Transfer Object (DTO) for a kit item. Used for both requests
    /// (POST/PUT) and responses (GET).
    /// </summary>
    /// <remarks>
    /// Returning DTOs rather than entities means the API only exposes the
    /// fields it needs to, and avoids object cycles from navigation properties.
    /// </remarks>
    public class KitItemDto
    {
        /// <summary>The item's id. Ignored when creating a new item.</summary>
        public int KitItemId { get; set; }

        /// <summary>What the item is, for example "Helmet".</summary>
        [Required, MaxLength(50)]
        public string Description { get; set; } = string.Empty;

        /// <summary>The cost of hiring the item for one person for one day.</summary>
        [Range(0.0, double.MaxValue)]
        public double DailyHireCost { get; set; }

        /// <summary>
        /// Maps a <see cref="KitItem"/> entity to a DTO.
        /// </summary>
        public static KitItemDto FromModel(KitItem kitItem)
        {
            return new KitItemDto
            {
                KitItemId = kitItem.KitItemId,
                Description = kitItem.Description,
                DailyHireCost = kitItem.DailyHireCost
            };
        }
    }
}
