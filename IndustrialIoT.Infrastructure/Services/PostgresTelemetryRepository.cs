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
}
