using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IndustrialIoT.Infrastructure.Persistence;

// Development-time helper used to ensure the database exists before the app starts handling requests.
public static class DbInitializer
{
    public static async Task EnsureDatabaseAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IndustrialIoTDbContext>();

        await dbContext.Database.EnsureCreatedAsync();

        // Ensure the current-state table exists even when the database was created in an earlier step.
        await dbContext.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS device_status (
                device_id uuid PRIMARY KEY,
                temperature_celsius numeric NOT NULL,
                pressure_bar numeric NOT NULL,
                humidity_percentage numeric NOT NULL,
                last_updated_utc timestamp with time zone NOT NULL
            );
            """);

        await dbContext.Database.ExecuteSqlRawAsync("""
            CREATE UNIQUE INDEX IF NOT EXISTS ix_device_status_device_id
            ON device_status (device_id);
            """);
    }
}
