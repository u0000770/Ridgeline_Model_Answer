// =============================================================================
// Ridgeline.KitHire - start-up code.
//
// Program.cs does two jobs:
//   1. Registers services with the Dependency Injection (DI) container.
//   2. Builds the HTTP request pipeline (the middleware) and starts the app.
// =============================================================================
using Ridgeline.KitHire.Data;

var builder = WebApplication.CreateBuilder(args);

// ----- 1. Register services --------------------------------------------------

// Web API controllers (the classes in the Controllers folder)
builder.Services.AddControllers();

// Swagger/OpenAPI: describes the API and provides a test page at /swagger.
// See https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// The EF Core database context - one instance is created per HTTP request
builder.Services.AddDbContext<KitHireDbContext>();

// The class that adds test data on start-up
builder.Services.AddScoped<DbTestDataInitializer>();

var app = builder.Build();

// ----- 2. Configure the HTTP request pipeline --------------------------------

if (app.Environment.IsDevelopment())
{
    // Create the database (if needed) and add the test data
    await AddTestDataAsync(app);

    // Only show Swagger while developing
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redirect any http:// requests to https://
app.UseHttpsRedirection();

// Map the attribute-routed controllers, e.g. api/KitItems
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
