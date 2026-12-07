using Microsoft.EntityFrameworkCore;

namespace Ridgeline.Sites.Data
{
    /// <summary>
    /// Adds test data to an empty database when the service starts in the
    /// Development environment (see Program.cs).
    /// </summary>
    /// <remarks>
    /// Availability dates are created relative to TODAY rather than being fixed,
    /// so there are always bookable dates however long after the database was
    /// created you run the service. (If the data ever looks stale, delete
    /// Ridgeline.Sites.db from My Documents and it will be re-created.)
    /// </remarks>
    public class DbTestDataInitializer
    {
        /// <summary>How many days ahead (from today) to create availability for.</summary>
        private const int DaysOfAvailability = 90;

        /// <summary>The chance (0 to 1) that a site is free on any given day.</summary>
        private const double ChanceSiteIsFree = 0.7;

        private readonly SitesDbContext _context;

        /// <summary>
        /// The DbContext is supplied by Dependency Injection.
        /// </summary>
        public DbTestDataInitializer(SitesDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Creates/updates the database and seeds it if it is empty.
        /// </summary>
        public async Task InitializeAsync()
        {
            // Apply any migrations that have not been applied yet. This does the same
            // job as running Update-Database in the Package Manager Console, so the
            // service works "first time" after the solution is cloned.
            await _context.Database.MigrateAsync();

            // If there are already activity types the database has been seeded - stop.
            if (await _context.ActivityTypes.AnyAsync())
            {
                return;
            }

            // ----- Activity types (the three-letter codes the Trips app uses) -----
            var activityTypes = new List<ActivityType>
            {
                new ActivityType { Id = "KAY", Title = "Kayaking" },
                new ActivityType { Id = "CLB", Title = "Rock Climbing" },
                new ActivityType { Id = "GRG", Title = "Gorge Scrambling" },
                new ActivityType { Id = "HIL", Title = "Hill Walking" },
                new ActivityType { Id = "CAV", Title = "Caving" }
            };
            _context.ActivityTypes.AddRange(activityTypes);

            // ----- Sites -----
            var sites = new List<Site>
            {
                new Site { Code = "LKMER", Name = "Lakemere Water", Capacity = 40,
                           Description = "Sheltered lake with a shingle launch beach and an easy lakeside path." },
                new Site { Code = "RAVNC", Name = "Raven Crag", Capacity = 24,
                           Description = "South-facing gritstone crag with short beginner routes and a ridge walk above." },
                new Site { Code = "FALLG", Name = "Falls Gill Gorge", Capacity = 20,
                           Description = "Wooded gorge with pools, slides and small waterfalls." },
                new Site { Code = "DEEPC", Name = "Deepdale Caverns", Capacity = 16,
                           Description = "Show cave with wild-caving passages and an indoor climbing wall." }
            };
            _context.Sites.AddRange(sites);

            // ----- Suitability: which activities can run at which sites -----
            var suitabilities = new List<Suitability>
            {
                new Suitability { SiteCode = "LKMER", ActivityTypeId = "KAY" },
                new Suitability { SiteCode = "LKMER", ActivityTypeId = "HIL" },
                new Suitability { SiteCode = "RAVNC", ActivityTypeId = "CLB" },
                new Suitability { SiteCode = "RAVNC", ActivityTypeId = "HIL" },
                new Suitability { SiteCode = "FALLG", ActivityTypeId = "GRG" },
                new Suitability { SiteCode = "DEEPC", ActivityTypeId = "CAV" },
                new Suitability { SiteCode = "DEEPC", ActivityTypeId = "CLB" }
            };
            _context.Suitabilities.AddRange(suitabilities);

            // ----- Availability: a random selection of dates for each site -----

            // A fixed seed (0) makes the "random" dates the same every time the
            // database is created on the same day, which helps when testing.
            var random = new Random(0);

            // The normal daily fee for each site (the actual fee varies a little by day)
            var baseFees = new Dictionary<string, double>
            {
                { "LKMER", 120.0 },
                { "RAVNC", 90.0 },
                { "FALLG", 80.0 },
                { "DEEPC", 150.0 }
            };

            for (int day = 0; day < DaysOfAvailability; day++)
            {
                var date = DateTime.Today.AddDays(day);

                foreach (var site in sites)
                {
                    // Skip some days so not every site is free every day
                    if (random.NextDouble() > ChanceSiteIsFree)
                    {
                        continue;
                    }

                    // Fee is between 100% and 150% of the base fee, rounded to pence
                    var fee = Math.Round(baseFees[site.Code] * (1.0 + random.NextDouble() * 0.5), 2);

                    _context.Availabilities.Add(new Availability
                    {
                        Date = date,
                        SiteCode = site.Code,
                        DailyFee = fee
                    });
                }
            }

            // Save everything in one go
            await _context.SaveChangesAsync();
        }
    }
}
