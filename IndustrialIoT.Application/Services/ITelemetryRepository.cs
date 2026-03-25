using IndustrialIoT.Domain.Entities;

namespace IndustrialIoT.Application.Services;

public interface ITelemetryRepository
{
    Task AddAsync(TelemetryRecord telemetryRecord, CancellationToken cancellationToken = default);
    Task AddAlarmAsync(Alarm alarm, CancellationToken cancellationToken = default);
    Task ClearAllAsync(CancellationToken cancellationToken = default);
    Task UpsertDeviceStatusAsync(DeviceStatus status, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<TelemetryRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<TelemetryRecord>> GetLastAsync(CancellationToken cancellationToken = default);
    Task<TelemetryRecord?> GetLastByDeviceAsync(Guid deviceId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Alarm>> GetAllAlarmsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Alarm>> GetActiveAlarmsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<DeviceStatus>> GetAllDeviceStatusAsync(CancellationToken cancellationToken = default);
}
