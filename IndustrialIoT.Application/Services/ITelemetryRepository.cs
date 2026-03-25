using IndustrialIoT.Domain.Entities;

namespace IndustrialIoT.Application.Services;

public interface ITelemetryRepository
{
    Task AddAsync(TelemetryRecord telemetryRecord, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<TelemetryRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<TelemetryRecord>> GetLastAsync(CancellationToken cancellationToken = default);
    Task<TelemetryRecord?> GetLastByDeviceAsync(Guid deviceId, CancellationToken cancellationToken = default);
}
