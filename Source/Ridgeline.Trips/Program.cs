// =============================================================================
// Ridgeline.Trips - start-up code for the staff intranet application.
//
// Program.cs does two jobs:
//   1. Registers services with the Dependency Injection (DI) container.
//   2. Builds the HTTP request pipeline (the middleware) and starts the app.
// =============================================================================
using Microsoft.AspNetCore.Identity;
using Ridgeline.Trips.Data;
using Ridgeline.Trips.Services;

var builder = WebApplication.CreateBuilder(args);

// ----- 1. Register services --------------------------------------------------

// The EF Core database context - one instance is created per HTTP request
builder.Services.AddDbContext<TripsDbContext>();

// ASP.NET Core Identity (individual user accounts) with roles, stored in the
// same database as the trips. RequireConfirmedAccount = false because this is
// an intranet prototype with no email sending.
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<TripsDbContext>();

// The service class that talks to Ridgeline.Sites. AddHttpClient registers it
// AND gives it an HttpClient managed by IHttpClientFactory (which avoids
// running out of network sockets).
builder.Services.AddHttpClient<SiteService>();

// The class that adds test data on start-up
builder.Services.AddScoped<DbTestDataInitializer>();

// Razor Pages. Every page in these folders requires the user to be logged in.
// Pages that need a particular role add [Authorize(Roles = ...)] on top.
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Trips");
    options.Conventions.AuthorizeFolder("/Sites");
    options.Conventions.AuthorizeFolder("/Participants");
    options.Conventions.AuthorizeFolder("/TripBookings");
    options.Conventions.AuthorizeFolder("/Instructors");
    options.Conventions.AuthorizeFolder("/Assignments");
});

var app = builder.Build();

// ----- 2. Configure the HTTP request pipeline --------------------------------

if (app.Environment.IsDevelopment())
{
    // Create the database (if needed) and add the roles, users and test data
    await AddTestDataAsync(app);
}
else
{
    // Show a friendly error page instead of exception details
    app.UseExceptionHandler("/Error");
    // HSTS tells browsers to only use HTTPS. The default is 30 days.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();          // serves files from wwwroot (CSS, JavaScript, Bootstrap)

app.UseRouting();

app.UseAuthentication();       // who is the user? (reads the login cookie)
app.UseAuthorization();        // are they allowed to see this page?

app.MapRazorPages();

app.Run();

// ----- Helper methods ----------------------------------------------------------

// Runs the DbTestDataInitializer. A scope must be created because the DbContext
// (and therefore the initializer) is a "scoped" service - it normally lives for
// one HTTP request, and there is no request during start-up.
async Task AddTestDataAsync(IHost host)
{
    using var scope = host.Services.CreateScope();
    var initializer = scope.ServiceProvider.GetRequiredService<DbTestDataInitializer>();
    await initializer.InitializeAsync();
}
