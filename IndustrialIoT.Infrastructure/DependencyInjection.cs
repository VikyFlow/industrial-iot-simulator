using IndustrialIoT.Application.Services;
using IndustrialIoT.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace IndustrialIoT.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ITelemetryRepository, InMemoryTelemetryRepository>();
        services.AddScoped<ITelemetryIngestionService, TelemetryIngestionService>();

        return services;
    }
}
