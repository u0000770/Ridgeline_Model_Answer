using Microsoft.EntityFrameworkCore;

namespace Ridgeline.KitHire.Data
{
    /// <summary>
    /// The Entity Framework Core database context for the Kit Hire service.
    /// Each DbSet below becomes a table in the SQLite database.
    /// </summary>
    public class KitHireDbContext : DbContext
    {
        // "=> Set<T>()" works like "{ get; set; }" but tells the compiler the
        // property is never null, so there are no nullable warnings.

        /// <summary>The individual items of kit.</summary>
        public DbSet<KitItem> KitItems => Set<KitItem>();

        /// <summary>The kit packs (bundles of items).</summary>
        public DbSet<KitPack> KitPacks => Set<KitPack>();

        /// <summary>Which items are in which packs.</summary>
        public DbSet<PackKitItem> PackKitItems => Set<PackKitItem>();

        /// <summary>The kit bookings made for trips.</summary>
        public DbSet<KitBooking> KitBookings => Set<KitBooking>();

        /// <summary>
        /// Full path of the SQLite database file.
        /// </summary>
        public string DbPath { get; }

        /// <summary>
        /// Creates the context and works out where the database file lives
        /// (the user's "My Documents" folder).
        /// </summary>
        public KitHireDbContext()
        {
            var folder = Environment.SpecialFolder.MyDocuments;
            var path = Environment.GetFolderPath(folder);
            DbPath = Path.Join(path, "Ridgeline.KitHire.db");
        }

        /// <summary>
        /// Tells EF Core to use SQLite with the database file worked out above.
        /// </summary>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlite($"Data Source={DbPath}");
        }

        /// <summary>
        /// Configures composite keys and relationships with the Fluent API.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ----- PackKitItem: many-to-many link between KitPack and KitItem -----

            // Composite primary key: an item can only be in a pack once
            modelBuilder.Entity<PackKitItem>()
                        .HasKey(pk => new { pk.KitPackId, pk.KitItemId });

            // A pack has many items
            modelBuilder.Entity<PackKitItem>()
                        .HasOne(pk => pk.KitPack)
                        .WithMany(p => p.PackKitItems)
                        .HasForeignKey(pk => pk.KitPackId);

            // An item can be in many packs
            modelBuilder.Entity<PackKitItem>()
                        .HasOne(pk => pk.KitItem)
                        .WithMany(i => i.PackKitItems)
                        .HasForeignKey(pk => pk.KitItemId);

            // ----- KitBooking: many bookings for one pack -----

            // Restrict (rather than the default Cascade) means the database
            // refuses to delete a pack that still has bookings, instead of
            // silently deleting the bookings as well.
            modelBuilder.Entity<KitPack>()
                        .HasMany(p => p.KitBookings)
                        .WithOne(b => b.KitPack)
                        .HasForeignKey(b => b.KitPackId)
                        .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
