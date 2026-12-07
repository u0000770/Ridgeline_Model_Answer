using System.ComponentModel.DataAnnotations;

namespace Ridgeline.KitHire.Data
{
    /// <summary>
    /// A single item of equipment that Ridgeline hires out, for example a
    /// helmet or a buoyancy aid. (The equivalent of a FoodItem in Apex.Catering.)
    /// </summary>
    public class KitItem
    {
        /// <summary>
        /// Primary key. EF Core makes an int property called "&lt;ClassName&gt;Id"
        /// the key automatically, and the database generates its value.
        /// </summary>
        public int KitItemId { get; set; }

        /// <summary>
        /// What the item is, for example "Helmet".
        /// </summary>
        [Required, MaxLength(50)]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// The cost of hiring one of these items for one person for one day.
        /// </summary>
        [Range(0.0, double.MaxValue)]
        public double DailyHireCost { get; set; }

        /// <summary>
        /// Navigation property: the packs this item is part of (many-to-many
        /// via the <see cref="PackKitItem"/> link table).
        /// </summary>
        public List<PackKitItem>? PackKitItems { get; set; }
    }
}
