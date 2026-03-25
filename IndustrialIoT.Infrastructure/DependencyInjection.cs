using IndustrialIoT.Application.Services;
using IndustrialIoT.Infrastructure.Persistence;
using IndustrialIoT.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace IndustrialIoT.Infrastructure;

// Central place to register infrastructure services into ASP.NET's DI container.
// This keeps Program.cs small and moves technical wiring into the Infrastructure layer.
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Read the database connection string from configuration.
        // A fallback value is provided for local development if the setting is missing.
        var connectionString = configuration.GetConnectionString("IndustrialIoTDatabase")
            ?? "Host=localhost;Port=5432;Database=industrial_iot_simulator;Username=postgres;Password=postgres";

        // Register the EF Core DbContext using PostgreSQL as the database provider.
        // AddDbContext registers the context with a scoped lifetime by default.
        services.AddDbContext<IndustrialIoTDbContext>(options =>
            options.UseNpgsql(connectionString));
        // Register the concrete repository used to persist and read telemetry from PostgreSQL.
        services.AddScoped<ITelemetryRepository, PostgresTelemetryRepository>();
        // Register the service that handles the telemetry ingestion flow.
        services.AddScoped<ITelemetryIngestionService, TelemetryIngestionService>();

        return services;
    }
}
