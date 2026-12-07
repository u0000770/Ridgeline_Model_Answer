using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Ridgeline.Trips.Data
{
    /// <summary>
    /// The Entity Framework Core database context for the Trips application.
    /// </summary>
    /// <remarks>
    /// It inherits from <see cref="IdentityDbContext"/> rather than DbContext, so
    /// the ASP.NET Core Identity tables (users, roles, etc.) are kept in the same
    /// database as the trips data.
    /// </remarks>
    public class TripsDbContext : IdentityDbContext
    {
        // "=> Set<T>()" works like "{ get; set; }" but tells the compiler the
        // property is never null, so there are no nullable warnings.

        /// <summary>The trips.</summary>
        public DbSet<Trip> Trips => Set<Trip>();

        /// <summary>The participants (members of the public).</summary>
        public DbSet<Participant> Participants => Set<Participant>();

        /// <summary>Which participants are booked on which trips.</summary>
        public DbSet<TripBooking> TripBookings => Set<TripBooking>();

        /// <summary>The instructors.</summary>
        public DbSet<Instructor> Instructors => Set<Instructor>();

        /// <summary>Which instructors are assigned to which trips.</summary>
        public DbSet<Assignment> Assignments => Set<Assignment>();

        /// <summary>
        /// Full path of the SQLite database file.
        /// </summary>
        public string DbPath { get; }

        /// <summary>
        /// Creates the context and works out where the database file lives
        /// (the user's "My Documents" folder).
        /// </summary>
        public TripsDbContext()
        {
            var folder = Environment.SpecialFolder.MyDocuments;
            var path = Environment.GetFolderPath(folder);
            DbPath = Path.Join(path, "Ridgeline.Trips.db");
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
        /// Configures composite keys, relationships and the soft-delete filter
        /// with the Fluent API.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // IMPORTANT: call the base method first - it configures the Identity tables
            base.OnModelCreating(modelBuilder);

            // ----- Composite primary keys for the two link tables -----

            modelBuilder.Entity<TripBooking>()
                        .HasKey(tb => new { tb.TripId, tb.ParticipantId });

            modelBuilder.Entity<Assignment>()
                        .HasKey(a => new { a.TripId, a.InstructorId });

            // ----- Trips <-> Participants (many-to-many via TripBooking) -----

            modelBuilder.Entity<TripBooking>()
                        .HasOne(tb => tb.Trip)
                        .WithMany(t => t.TripBookings)
                        .HasForeignKey(tb => tb.TripId);

            modelBuilder.Entity<TripBooking>()
                        .HasOne(tb => tb.Participant)
                        .WithMany(p => p.TripBookings)
                        .HasForeignKey(tb => tb.ParticipantId);

            // ----- Trips <-> Instructors (many-to-many via Assignment) -----

            modelBuilder.Entity<Assignment>()
                        .HasOne(a => a.Trip)
                        .WithMany(t => t.Assignments)
                        .HasForeignKey(a => a.TripId);

            modelBuilder.Entity<Assignment>()
                        .HasOne(a => a.Instructor)
                        .WithMany(i => i.Assignments)
                        .HasForeignKey(a => a.InstructorId);

            // ----- Soft delete -----

            // A global query filter is added to EVERY query on Trips automatically,
            // so cancelled trips can never be shown by accident (e.g. by forgetting
            // a Where clause on one page).
            modelBuilder.Entity<Trip>()
                        .HasQueryFilter(t => !t.IsCancelled);

            // Matching filters on the two link tables, so bookings and assignments
            // that belong to a cancelled trip are hidden too. (Without these, EF Core
            // warns that a filtered entity is the required end of a relationship.)
            modelBuilder.Entity<TripBooking>()
                        .HasQueryFilter(tb => !tb.Trip!.IsCancelled);

            modelBuilder.Entity<Assignment>()
                        .HasQueryFilter(a => !a.Trip!.IsCancelled);
        }
    }
}
