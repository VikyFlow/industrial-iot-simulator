using IndustrialIoT.Application.Services;
using IndustrialIoT.Domain.Entities;
using IndustrialIoT.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IndustrialIoT.Infrastructure.Services;

public class PostgresTelemetryRepository : ITelemetryRepository
{
    private readonly IndustrialIoTDbContext _dbContext;

    public PostgresTelemetryRepository(IndustrialIoTDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(TelemetryRecord telemetryRecord, CancellationToken cancellationToken = default)
    {
        _dbContext.TelemetryRecords.Add(telemetryRecord);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task AddAlarmAsync(Alarm alarm, CancellationToken cancellationToken = default)
    {
        _dbContext.Alarms.Add(alarm);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task ClearAllAsync(CancellationToken cancellationToken = default)
    {
        _dbContext.TelemetryRecords.RemoveRange(_dbContext.TelemetryRecords);
        _dbContext.DeviceStatuses.RemoveRange(_dbContext.DeviceStatuses);
        _dbContext.Alarms.RemoveRange(_dbContext.Alarms);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpsertDeviceStatusAsync(DeviceStatus status, CancellationToken cancellationToken = default)
    {
        var existingStatus = await _dbContext.DeviceStatuses
            .FirstOrDefaultAsync(deviceStatus => deviceStatus.DeviceId == status.DeviceId, cancellationToken);

        if (existingStatus is null)
        {
            _dbContext.DeviceStatuses.Add(status);
        }
        else
        {
            existingStatus.TemperatureCelsius = status.TemperatureCelsius;
            existingStatus.PressureBar = status.PressureBar;
            existingStatus.HumidityPercentage = status.HumidityPercentage;
            existingStatus.LastUpdatedUtc = status.LastUpdatedUtc;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<TelemetryRecord>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.TelemetryRecords
            .OrderBy(record => record.RecordedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<TelemetryRecord>> GetLastAsync(CancellationToken cancellationToken = default)
    {
        var lastRecord = await _dbContext.TelemetryRecords
            .OrderByDescending(record => record.RecordedAtUtc)
            .Take(1)
            .ToListAsync(cancellationToken);

        return lastRecord;
    }

    public async Task<TelemetryRecord?> GetLastByDeviceAsync(Guid deviceId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.TelemetryRecords
            .Where(record => record.DeviceId == deviceId)
            .OrderByDescending(record => record.RecordedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<DeviceStatus>> GetAllDeviceStatusAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.DeviceStatuses
            .OrderBy(status => status.DeviceId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Alarm>> GetAllAlarmsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Alarms
            .OrderByDescending(alarm => alarm.TriggeredAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Alarm>> GetActiveAlarmsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Alarms
            .Where(alarm => alarm.IsActive)
            .OrderByDescending(alarm => alarm.TriggeredAtUtc)
            .ToListAsync(cancellationToken);
    }
}
