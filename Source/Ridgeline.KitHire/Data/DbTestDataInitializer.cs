using Microsoft.EntityFrameworkCore;

namespace Ridgeline.KitHire.Data
{
    /// <summary>
    /// Adds test data to an empty database when the service starts in the
    /// Development environment (see Program.cs).
    /// </summary>
    public class DbTestDataInitializer
    {
        private readonly KitHireDbContext _context;

        /// <summary>
        /// The DbContext is supplied by Dependency Injection.
        /// </summary>
        public DbTestDataInitializer(KitHireDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Creates/updates the database and seeds it if it is empty.
        /// </summary>
        public async Task InitializeAsync()
        {
            // Apply any pending migrations (same as running Update-Database)
            await _context.Database.MigrateAsync();

            // If there are already kit items the database has been seeded - stop.
            if (await _context.KitItems.AnyAsync())
            {
                return;
            }

            // ----- Kit items -----
            // Objects are kept in variables so they can be linked to packs below
            // without needing to know the ids the database will generate.
            var helmet = new KitItem { Description = "Helmet", DailyHireCost = 2.50 };
            var buoyancyAid = new KitItem { Description = "Buoyancy Aid", DailyHireCost = 4.00 };
            var wetsuit = new KitItem { Description = "Wetsuit", DailyHireCost = 6.00 };
            var harness = new KitItem { Description = "Climbing Harness", DailyHireCost = 3.50 };
            var climbingShoes = new KitItem { Description = "Climbing Shoes", DailyHireCost = 4.50 };
            var headTorch = new KitItem { Description = "Head Torch", DailyHireCost = 2.00 };
            var waterproof = new KitItem { Description = "Waterproof Jacket", DailyHireCost = 3.00 };

            _context.KitItems.AddRange(helmet, buoyancyAid, wetsuit, harness,
                                       climbingShoes, headTorch, waterproof);

            // ----- Kit packs -----
            var kayakPack = new KitPack { PackName = "Kayak Pack" };
            var climbingPack = new KitPack { PackName = "Climbing Pack" };
            var cavingPack = new KitPack { PackName = "Caving Pack" };

            _context.KitPacks.AddRange(kayakPack, climbingPack, cavingPack);

            // ----- Which items are in which packs -----
            _context.PackKitItems.AddRange(
                new PackKitItem { KitPack = kayakPack, KitItem = helmet },
                new PackKitItem { KitPack = kayakPack, KitItem = buoyancyAid },
                new PackKitItem { KitPack = kayakPack, KitItem = wetsuit },
                new PackKitItem { KitPack = climbingPack, KitItem = helmet },
                new PackKitItem { KitPack = climbingPack, KitItem = harness },
                new PackKitItem { KitPack = climbingPack, KitItem = climbingShoes },
                new PackKitItem { KitPack = cavingPack, KitItem = helmet },
                new PackKitItem { KitPack = cavingPack, KitItem = headTorch },
                new PackKitItem { KitPack = cavingPack, KitItem = waterproof });

            // ----- Kit bookings -----
            // ClientReferenceId values match the trip ids in the Trips test data
            // (trip 1 = Lakemere Paddle Day, trip 2 = Raven Crag Climbing Taster).
            _context.KitBookings.AddRange(
                new KitBooking { ClientReferenceId = 1, NumberOfParticipants = 3, KitPack = kayakPack },
                new KitBooking { ClientReferenceId = 2, NumberOfParticipants = 9, KitPack = climbingPack });

            // Save everything in one go
            await _context.SaveChangesAsync();
        }
    }
}
