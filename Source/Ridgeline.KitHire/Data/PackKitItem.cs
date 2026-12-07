namespace Ridgeline.KitHire.Data
{
    /// <summary>
    /// Link (join) table between <see cref="KitPack"/> and <see cref="KitItem"/>:
    /// one row means "this item is in this pack". (The equivalent of
    /// MenuFoodItem in Apex.Catering.)
    /// </summary>
    /// <remarks>
    /// The primary key is the pair (<see cref="KitPackId"/>, <see cref="KitItemId"/>).
    /// Composite keys are defined with the Fluent API in
    /// <see cref="KitHireDbContext.OnModelCreating"/>.
    /// </remarks>
    public class PackKitItem
    {
        /// <summary>Foreign key to the pack (part of the composite key).</summary>
        public int KitPackId { get; set; }

        /// <summary>Navigation property to the pack.</summary>
        public KitPack? KitPack { get; set; }

        /// <summary>Foreign key to the item (part of the composite key).</summary>
        public int KitItemId { get; set; }

        /// <summary>Navigation property to the item.</summary>
        public KitItem? KitItem { get; set; }
    }
}
