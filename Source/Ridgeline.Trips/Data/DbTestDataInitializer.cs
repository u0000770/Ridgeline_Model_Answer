using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Ridgeline.Trips.Data
{
    /// <summary>
    /// Adds the Identity roles, test users and test data when the application
    /// starts in the Development environment (see Program.cs).
    /// </summary>
    public class DbTestDataInitializer
    {
        /// <summary>
        /// Password given to every test user. For development only - it must
        /// never be used outside of a local test database.
        /// </summary>
        private const string TestPassword = "Password1!";

        private readonly TripsDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        /// <summary>
        /// The DbContext and the Identity managers are supplied by Dependency Injection.
        /// </summary>
        public DbTestDataInitializer(TripsDbContext context,
                                     UserManager<IdentityUser> userManager,
                                     RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        /// <summary>
        /// Creates/updates the database, then adds the roles, users and test data.
        /// </summary>
        public async Task InitializeAsync()
        {
            // Apply any pending migrations (same as running Update-Database)
            await _context.Database.MigrateAsync();

            // Roles and users are checked one by one, so this is safe to run every time
            await AddRolesAndUsersAsync();

            // If there are already instructors the trips data has been seeded - stop.
            if (await _context.Instructors.AnyAsync())
            {
                return;
            }

            // ----- Instructors -----
            // Objects are kept in variables so they can be linked to trips below
            // without needing to know the ids the database will generate.
            var rhys = new Instructor { FirstName = "Rhys", LastName = "Morgan", IsLeadInstructor = true };
            var sara = new Instructor { FirstName = "Sara", LastName = "Lewis", IsLeadInstructor = false };
            var tom = new Instructor { FirstName = "Tom", LastName = "Hughes", IsLeadInstructor = false };
            var nia = new Instructor { FirstName = "Nia", LastName = "Evans", IsLeadInstructor = true };
            var owen = new Instructor { FirstName = "Owen", LastName = "Price", IsLeadInstructor = false };
            _context.Instructors.AddRange(rhys, sara, tom, nia, owen);

            // ----- Participants -----
            var participants = new List<Participant>
            {
                new Participant { FirstName = "Amy", LastName = "Clarke", Email = "amy.clarke@example.com" },
                new Participant { FirstName = "Ben", LastName = "Foster", Email = "ben.foster@example.com" },
                new Participant { FirstName = "Chloe", LastName = "Grant", Email = "chloe.grant@example.com" },
                new Participant { FirstName = "Dev", LastName = "Shah", Email = "dev.shah@example.com" },
                new Participant { FirstName = "Ella", LastName = "Hart", Email = "ella.hart@example.com" },
                new Participant { FirstName = "Finley", LastName = "Moss", Email = "finley.moss@example.com" },
                new Participant { FirstName = "Grace", LastName = "Bell", Email = "grace.bell@example.com" },
                new Participant { FirstName = "Harvey", LastName = "Lane", Email = "harvey.lane@example.com" },
                new Participant { FirstName = "Iris", LastName = "Cole", Email = "iris.cole@example.com" },
                new Participant { FirstName = "Josh", LastName = "Reid", Email = "josh.reid@example.com" },
                new Participant { FirstName = "Kate", LastName = "Fox", Email = "kate.fox@example.com" },
                new Participant { FirstName = "Leo", LastName = "Ward", Email = "leo.ward@example.com" }
            };
            _context.Participants.AddRange(participants);

            // ----- Trips -----
            // Dates are relative to today so there is always one past trip and two upcoming trips.
            var today = DateTime.Today;
            var paddleDay = new Trip { Title = "Lakemere Paddle Day", Date = today.AddDays(-7), ActivityTypeId = "KAY" };
            var climbingTaster = new Trip { Title = "Raven Crag Climbing Taster", Date = today.AddDays(14), ActivityTypeId = "CLB" };
            var cavingTaster = new Trip { Title = "Deepdale Caving Taster", Date = today.AddDays(30), ActivityTypeId = "CAV" };
            _context.Trips.AddRange(paddleDay, climbingTaster, cavingTaster);

            // ----- Trip bookings (participants on trips) -----

            // Past trip: two participants attended, one did not turn up
            _context.TripBookings.AddRange(
                new TripBooking { Trip = paddleDay, Participant = participants[0], Attended = true },
                new TripBooking { Trip = paddleDay, Participant = participants[1], Attended = true },
                new TripBooking { Trip = paddleDay, Participant = participants[2], Attended = false });

            // Climbing taster: 9 participants (participant 1, then participants 4 to 11)
            _context.TripBookings.Add(new TripBooking { Trip = climbingTaster, Participant = participants[0] });
            foreach (var participant in participants.Skip(3).Take(8))
            {
                _context.TripBookings.Add(new TripBooking { Trip = climbingTaster, Participant = participant });
            }

            // Caving taster: one participant
            _context.TripBookings.Add(new TripBooking { Trip = cavingTaster, Participant = participants[1] });

            // ----- Assignments (instructors on trips) -----
            // The climbing taster deliberately has 9 participants but only ONE
            // instructor, who is not a lead instructor, so both warnings show.
            _context.Assignments.AddRange(
                new Assignment { Trip = paddleDay, Instructor = rhys },
                new Assignment { Trip = paddleDay, Instructor = sara },
                new Assignment { Trip = climbingTaster, Instructor = tom },
                new Assignment { Trip = cavingTaster, Instructor = nia });

            // Save everything in one go
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Creates the two roles (if missing) and one test user for each role,
        /// plus a user with no role (ordinary office staff).
        /// </summary>
        private async Task AddRolesAndUsersAsync()
        {
            string[] roleNames = { Roles.Manager, Roles.SeniorInstructor };
            foreach (var roleName in roleNames)
            {
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    await _roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            await AddUserAsync("manager@ridgeline.com", Roles.Manager);
            await AddUserAsync("senior@ridgeline.com", Roles.SeniorInstructor);
            await AddUserAsync("office@ridgeline.com", null);
        }

        /// <summary>
        /// Creates one user (if they do not already exist) and adds them to a role.
        /// </summary>
        /// <param name="email">The email address, also used as the user name.</param>
        /// <param name="role">The role to add the user to, or null for no role.</param>
        private async Task AddUserAsync(string email, string? role)
        {
            if (await _userManager.FindByEmailAsync(email) != null)
            {
                return;   // The user already exists
            }

            // EmailConfirmed = true so the test user can log in straight away
            var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            await _userManager.CreateAsync(user, TestPassword);

            if (role != null)
            {
                await _userManager.AddToRoleAsync(user, role);
            }
        }
    }
}
