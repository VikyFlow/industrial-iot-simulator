using IndustrialIoT.Application.Services;
using IndustrialIoT.Domain.Entities;

namespace IndustrialIoT.Infrastructure.Services;

public class InMemoryTelemetryRepository : ITelemetryRepository
{
    private readonly List<TelemetryRecord> _telemetryRecords = [];
    private readonly Dictionary<Guid, DeviceStatus> _deviceStatuses = [];
    private readonly List<Alarm> _alarms = [];
    private readonly object _lock = new();

    // Adds a telemetry record to the in-memory collection.
    // Returns a Task to keep an async-compatible API, even though the operation is synchronous.
    public Task AddAsync(TelemetryRecord telemetryRecord, CancellationToken cancellationToken = default)
    {
        // The lock ensures thread safety.
        // Only one thread at a time can access this critical section.
        lock (_lock)
        {
            // Add the telemetry record to the internal list.
            // this happens when you click the send button, a new record is saved and added to the list 
            _telemetryRecords.Add(telemetryRecord);
        }

        // No real asynchronous work is performed.
        // Task.CompletedTask is used to satisfy the async method contract.
        return Task.CompletedTask;
    }

    public Task AddAlarmAsync(Alarm alarm, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            _alarms.Add(alarm);
        }

        return Task.CompletedTask;
    }

    public Task ClearAllAsync(CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            _telemetryRecords.Clear();
            _deviceStatuses.Clear();
            _alarms.Clear();
        }

        return Task.CompletedTask;
    }

    public Task UpsertDeviceStatusAsync(DeviceStatus status, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            _deviceStatuses[status.DeviceId] = status;
        }

        return Task.CompletedTask;
    }

    // Retrieves all telemetry records as a read-only collection.
    // Returns a Task to maintain an async-compatible interface.
    public Task<IReadOnlyCollection<TelemetryRecord>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // Lock is required to prevent concurrent modification while reading the list.
        lock (_lock)
        {
            // Create a copy of the internal list.
            // This prevents external callers from modifying the original collection.
            var copy = _telemetryRecords.ToList();

            // Wrap the result in a completed Task.
            // This is not true async execution, just an async-friendly return type.
            return Task.FromResult<IReadOnlyCollection<TelemetryRecord>>(copy);
        }
    }

        // Retrieves all telemetry records as a read-only collection.
    // Returns a Task to maintain an async-compatible interface.
    public Task<IReadOnlyCollection<TelemetryRecord>> GetLastAsync(CancellationToken cancellationToken = default)
    {
        // Lock is required to prevent concurrent modification while reading the list.
        lock (_lock)
        {
            // Create a copy of the internal list.
            // This prevents external callers from modifying the original collection.
            var list = _telemetryRecords.Count > 0
            ? new List<TelemetryRecord> { _telemetryRecords[_telemetryRecords.Count - 1] }
            : new List<TelemetryRecord>();

            // Wrap the result in a completed Task.
            // This is not true async execution, just an async-friendly return type.
            return Task.FromResult<IReadOnlyCollection<TelemetryRecord>>(list);
        }
    }

    public Task<TelemetryRecord?> GetLastByDeviceAsync(Guid deviceId, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            // Filter records for the requested device and pick the most recent one.
            var latestRecord = _telemetryRecords
                .Where(record => record.DeviceId == deviceId)
                .OrderByDescending(record => record.RecordedAtUtc)
                .FirstOrDefault();

            return Task.FromResult(latestRecord);
        }
    }

    public Task<IReadOnlyCollection<DeviceStatus>> GetAllDeviceStatusAsync(CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var statuses = _deviceStatuses.Values
                .OrderBy(status => status.DeviceId)
                .ToList();

            return Task.FromResult<IReadOnlyCollection<DeviceStatus>>(statuses);
        }
    }

    public Task<IReadOnlyCollection<Alarm>> GetAllAlarmsAsync(CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var alarms = _alarms
                .OrderByDescending(alarm => alarm.TriggeredAtUtc)
                .ToList();

            return Task.FromResult<IReadOnlyCollection<Alarm>>(alarms);
        }
    }

    public Task<IReadOnlyCollection<Alarm>> GetActiveAlarmsAsync(CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var alarms = _alarms
                .Where(alarm => alarm.IsActive)
                .OrderByDescending(alarm => alarm.TriggeredAtUtc)
                .ToList();

            return Task.FromResult<IReadOnlyCollection<Alarm>>(alarms);
        }
    }

}
