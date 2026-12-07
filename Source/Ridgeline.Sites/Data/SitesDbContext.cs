using Microsoft.EntityFrameworkCore;

namespace Ridgeline.Sites.Data
{
    /// <summary>
    /// The Entity Framework Core database context for the Sites service.
    /// Each DbSet below becomes a table in the SQLite database.
    /// </summary>
    public class SitesDbContext : DbContext
    {
        // Each DbSet is written as "=> Set<T>()" rather than "{ get; set; }".
        // It works the same way, but tells the compiler the property is never
        // null, so there are no nullable-reference-type warnings.

        /// <summary>The activity types (for example Kayaking).</summary>
        public DbSet<ActivityType> ActivityTypes => Set<ActivityType>();

        /// <summary>The outdoor sites (for example Lakemere Water).</summary>
        public DbSet<Site> Sites => Set<Site>();

        /// <summary>Which activity types can take place at which sites.</summary>
        public DbSet<Suitability> Suitabilities => Set<Suitability>();

        /// <summary>The dates each site is available, with the daily fee.</summary>
        public DbSet<Availability> Availabilities => Set<Availability>();

        /// <summary>The permits that reserve a site on a date.</summary>
        public DbSet<Permit> Permits => Set<Permit>();

        /// <summary>
        /// Full path of the SQLite database file.
        /// </summary>
        public string DbPath { get; }

        /// <summary>
        /// Creates the context and works out where the database file lives.
        /// The file is kept in the user's "My Documents" folder so it is easy
        /// to find and open with DB Browser for SQLite.
        /// </summary>
        public SitesDbContext()
        {
            var folder = Environment.SpecialFolder.MyDocuments;
            var path = Environment.GetFolderPath(folder);
            DbPath = Path.Join(path, "Ridgeline.Sites.db");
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
        /// Configures the parts of the model that cannot be expressed with
        /// attributes: composite keys and the relationships between tables
        /// (the Fluent API).
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ----- Suitability: many-to-many link between ActivityType and Site -----

            // Composite primary key: one row per (activity type, site) pair
            modelBuilder.Entity<Suitability>()
                        .HasKey(s => new { s.ActivityTypeId, s.SiteCode });

            // An activity type has many suitable sites
            modelBuilder.Entity<Suitability>()
                        .HasOne(s => s.ActivityType)
                        .WithMany(a => a.SuitableSites)
                        .HasForeignKey(s => s.ActivityTypeId);

            // A site is suitable for many activity types
            modelBuilder.Entity<Suitability>()
                        .HasOne(s => s.Site)
                        .WithMany(site => site.SuitableActivityTypes)
                        .HasForeignKey(s => s.SiteCode);

            // ----- Availability: the dates each site can be booked -----

            // Composite primary key: each site appears once per date
            modelBuilder.Entity<Availability>()
                        .HasKey(a => new { a.Date, a.SiteCode });

            // A site has many available dates
            modelBuilder.Entity<Availability>()
                        .HasOne(a => a.Site)
                        .WithMany(site => site.AvailableDates)
                        .HasForeignKey(a => a.SiteCode);

            // ----- Permit: one-to-one with Availability -----

            // A permit uses exactly one availability (site + date), and an
            // availability has at most one permit. The foreign key on Permit is
            // the pair (TripDate, SiteCode), which matches the composite key of
            // Availability (Date, SiteCode).
            modelBuilder.Entity<Permit>()
                        .HasOne(p => p.Availability)
                        .WithOne(a => a.Permit)
                        .HasForeignKey<Permit>(p => new { p.TripDate, p.SiteCode })
                        .IsRequired()
                        // Prevent an availability being deleted while a permit uses it
                        .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
