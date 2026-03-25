using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IndustrialIoT.Infrastructure.Persistence;

// Development-time helper used to ensure the database exists before the app starts handling requests.
public static class DbInitializer
{
    public static async Task EnsureDatabaseAsync(IServiceProvider serviceProvider)
    {
        // Create a temporary DI scope so we can safely resolve scoped services like DbContext.
        using var scope = serviceProvider.CreateScope();
        // Resolve the application's EF Core context from the service container.
        var dbContext = scope.ServiceProvider.GetRequiredService<IndustrialIoTDbContext>();
        // Create the database and schema if they do not already exist.
        // This is useful for early development, but in more mature projects migrations are usually preferred.
        await dbContext.Database.EnsureCreatedAsync();
    }
}
