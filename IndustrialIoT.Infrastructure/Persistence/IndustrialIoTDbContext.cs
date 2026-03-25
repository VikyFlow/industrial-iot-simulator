using IndustrialIoT.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IndustrialIoT.Infrastructure.Persistence;

// EF Core database context.
// This class is the application's gateway to the relational database.
// It defines which entities are stored and how they map to tables/columns.
public class IndustrialIoTDbContext : DbContext
{
    // The DbContext is created by ASP.NET through Dependency Injection.
    // DbContextOptions contains database-specific configuration such as:
    // - provider (PostgreSQL)
    // - connection string
    // - other EF Core options
    public IndustrialIoTDbContext(DbContextOptions<IndustrialIoTDbContext> options)
        : base(options)
    {
    }
    // Represents the telemetry_records table as a typed EF Core entry point.
    // Through this DbSet we can query, insert, update, and delete TelemetryRecord rows.
    public DbSet<TelemetryRecord> TelemetryRecords => Set<TelemetryRecord>();
    public DbSet<DeviceStatus> DeviceStatuses => Set<DeviceStatus>();
    public DbSet<Alarm> Alarms => Set<Alarm>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {   // Configure how the TelemetryRecord entity is mapped to the database schema.
        modelBuilder.Entity<TelemetryRecord>(entity =>
        {
            // Use an explicit table name instead of relying on EF Core conventions.
            entity.ToTable("telemetry_records");
            // Define the primary key of the table.
            entity.HasKey(record => record.Id);
            // Map C# property names to database column names.
            // This keeps C# code idiomatic (PascalCase) while keeping SQL schema readable (snake_case).
            entity.Property(record => record.Id).HasColumnName("id");
            entity.Property(record => record.DeviceId).HasColumnName("device_id");
            entity.Property(record => record.TemperatureCelsius).HasColumnName("temperature_celsius");
            entity.Property(record => record.PressureBar).HasColumnName("pressure_bar");
            entity.Property(record => record.HumidityPercentage).HasColumnName("humidity_percentage");
            entity.Property(record => record.RecordedAtUtc).HasColumnName("recorded_at_utc");
            // Add indexes on fields that are likely to be used in filters or sorting.
            // This improves query performance for common access patterns.
            entity.HasIndex(record => record.DeviceId);
            entity.HasIndex(record => record.RecordedAtUtc);
        });

        modelBuilder.Entity<DeviceStatus>(entity =>
        {
            entity.ToTable("device_status");
            entity.HasKey(status => status.DeviceId);

            entity.Property(status => status.DeviceId).HasColumnName("device_id");
            entity.Property(status => status.TemperatureCelsius).HasColumnName("temperature_celsius");
            entity.Property(status => status.PressureBar).HasColumnName("pressure_bar");
            entity.Property(status => status.HumidityPercentage).HasColumnName("humidity_percentage");
            entity.Property(status => status.LastUpdatedUtc).HasColumnName("last_updated_utc");

            entity.HasIndex(status => status.DeviceId).IsUnique();
        });

        modelBuilder.Entity<Alarm>(entity =>
        {
            entity.ToTable("alarms");
            entity.HasKey(alarm => alarm.Id);

            entity.Property(alarm => alarm.Id).HasColumnName("id");
            entity.Property(alarm => alarm.DeviceId).HasColumnName("device_id");
            entity.Property(alarm => alarm.Severity).HasColumnName("severity");
            entity.Property(alarm => alarm.Code).HasColumnName("code");
            entity.Property(alarm => alarm.Message).HasColumnName("message");
            entity.Property(alarm => alarm.IsActive).HasColumnName("is_active");
            entity.Property(alarm => alarm.IsAcknowledged).HasColumnName("is_acknowledged");
            entity.Property(alarm => alarm.TriggeredAtUtc).HasColumnName("triggered_at_utc");
            entity.Property(alarm => alarm.AcknowledgedAtUtc).HasColumnName("acknowledged_at_utc");

            entity.HasIndex(alarm => alarm.DeviceId);
            entity.HasIndex(alarm => alarm.IsActive);
            entity.HasIndex(alarm => alarm.TriggeredAtUtc);
        });
    }
}
