// =============================================================================
// Ridgeline.Sites - start-up code (the given web service).
//
// Program.cs does two jobs:
//   1. Registers services with the Dependency Injection (DI) container.
//   2. Builds the HTTP request pipeline (the middleware) and starts the app.
// =============================================================================
using Ridgeline.Sites.Data;

var builder = WebApplication.CreateBuilder(args);

// ----- 1. Register services --------------------------------------------------

// Web API controllers (the classes in the Controllers folder)
builder.Services.AddControllers();

// The EF Core database context - one instance is created per HTTP request
builder.Services.AddDbContext<SitesDbContext>();

// The class that adds test data on start-up
builder.Services.AddScoped<DbTestDataInitializer>();

var app = builder.Build();

// ----- 2. Configure the HTTP request pipeline --------------------------------

if (app.Environment.IsDevelopment())
{
    // Create the database (if needed) and add the test data
    await AddTestDataAsync(app);
}

// Redirect any http:// requests to https://
app.UseHttpsRedirection();

// Map the attribute-routed controllers, e.g. api/ActivityTypes
app.MapControllers();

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
