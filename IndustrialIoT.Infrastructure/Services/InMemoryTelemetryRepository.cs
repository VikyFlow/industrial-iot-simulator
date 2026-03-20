using IndustrialIoT.Application.Services;
using IndustrialIoT.Domain.Entities;

namespace IndustrialIoT.Infrastructure.Services;

public class InMemoryTelemetryRepository : ITelemetryRepository
{
    private readonly List<TelemetryRecord> _telemetryRecords = [];
    private readonly object _lock = new();

    public Task AddAsync(TelemetryRecord telemetryRecord, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            _telemetryRecords.Add(telemetryRecord);
        }

        return Task.CompletedTask;
    }

    public Task<IReadOnlyCollection<TelemetryRecord>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            // Return a copy so callers cannot modify the internal in-memory list.
            return Task.FromResult<IReadOnlyCollection<TelemetryRecord>>(_telemetryRecords.ToList());
        }
    }
}
