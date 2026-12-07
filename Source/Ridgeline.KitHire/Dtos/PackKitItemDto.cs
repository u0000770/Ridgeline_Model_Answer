using System.ComponentModel.DataAnnotations;

namespace Ridgeline.KitHire.Dtos
{
    /// <summary>
    /// Request body for POST api/KitPacks/AddKitItem - names the pack and the
    /// item to add to it.
    /// </summary>
    public class PackKitItemDto
    {
        /// <summary>The id of the pack.</summary>
        [Required]
        public int KitPackId { get; set; }

        /// <summary>The id of the item.</summary>
        [Required]
        public int KitItemId { get; set; }
    }
}
