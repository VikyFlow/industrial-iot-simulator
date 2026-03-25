using IndustrialIoT.Infrastructure;
using IndustrialIoT.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Enable MVC controllers for attribute-based API endpoints.
builder.Services.AddControllers();

// Register database access, repositories, and infrastructure services.
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Ensure the database exists before the application starts serving requests.
// This is convenient in development so the app can initialize itself.
await DbInitializer.EnsureDatabaseAsync(app.Services);

// Serve index.html automatically when opening the site root.
app.UseDefaultFiles();

// Serve static files such as the local HTML test page, CSS, and JavaScript.
app.UseStaticFiles();

// Minimal health-check endpoint used to verify that the app is running.
app.MapGet("/health", () => Results.Ok(new { Status = "Healthy" }));

// Map controller routes such as /api/telemetry.
app.MapControllers();

app.Run();
