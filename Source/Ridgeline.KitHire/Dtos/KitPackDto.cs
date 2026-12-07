using System.ComponentModel.DataAnnotations;
using Ridgeline.KitHire.Data;

namespace Ridgeline.KitHire.Dtos
{
    /// <summary>
    /// DTO for a kit pack, including the items in it.
    /// </summary>
    public class KitPackDto
    {
        /// <summary>The pack's id. Ignored when creating a new pack.</summary>
        public int KitPackId { get; set; }

        /// <summary>The name of the pack, for example "Kayak Pack".</summary>
        [Required, MaxLength(50)]
        public string PackName { get; set; } = string.Empty;

        /// <summary>
        /// The items in the pack. This is OUTPUT ONLY - it is ignored on
        /// POST/PUT. Use the AddKitItem and RemoveKitItem actions to change
        /// which items are in a pack.
        /// </summary>
        public List<KitItemDto> KitItems { get; set; } = [];

        /// <summary>
        /// Maps a <see cref="KitPack"/> entity to a DTO. For the item list to be
        /// filled in, <see cref="KitPack.PackKitItems"/> (and each one's
        /// <see cref="PackKitItem.KitItem"/>) must have been loaded with
        /// Include/ThenInclude.
        /// </summary>
        public static KitPackDto FromModel(KitPack kitPack)
        {
            return new KitPackDto
            {
                KitPackId = kitPack.KitPackId,
                PackName = kitPack.PackName,
                KitItems = kitPack.PackKitItems == null
                    ? []
                    : kitPack.PackKitItems
                             .Where(pk => pk.KitItem != null)
                             .Select(pk => KitItemDto.FromModel(pk.KitItem!))
                             .ToList()
            };
        }
    }
}
