using IndustrialIoT.Application.Contracts;
using IndustrialIoT.Application.Services;
using IndustrialIoT.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace IndustrialIoT.Infrastructure.Services;

public class TelemetryIngestionService : ITelemetryIngestionService
{
    private readonly ITelemetryRepository _telemetryRepository;
    private readonly ILogger<TelemetryIngestionService> _logger;

    public TelemetryIngestionService(
        ITelemetryRepository telemetryRepository,
        ILogger<TelemetryIngestionService> logger)
    {
        _telemetryRepository = telemetryRepository;
        _logger = logger;
    }

    public async Task IngestAsync(TelemetryRequest request, CancellationToken cancellationToken = default)
    {
        var telemetryRecord = new TelemetryRecord
        {
            Id = Guid.NewGuid(),
            DeviceId = request.DeviceId,
            TemperatureCelsius = request.TemperatureCelsius,
            PressureBar = request.PressureBar,
            HumidityPercentage = request.HumidityPercentage,
            RecordedAtUtc = request.RecordedAtUtc
        };

        // Historical telemetry keeps every reading that arrives from the device.
        await _telemetryRepository.AddAsync(telemetryRecord, cancellationToken);

        // Current device state keeps only the latest known values per device.
        var currentDeviceStatus = new DeviceStatus
        {
            DeviceId = request.DeviceId,
            TemperatureCelsius = request.TemperatureCelsius,
            PressureBar = request.PressureBar,
            HumidityPercentage = request.HumidityPercentage,
            LastUpdatedUtc = request.RecordedAtUtc
        };

        await _telemetryRepository.UpsertDeviceStatusAsync(currentDeviceStatus, cancellationToken);

        _logger.LogInformation(
            "Telemetry received. DeviceId: {DeviceId}, Temperature: {TemperatureCelsius} C, Pressure: {PressureBar} bar, Humidity: {HumidityPercentage} %, RecordedAtUtc: {RecordedAtUtc}",
            telemetryRecord.DeviceId,
            telemetryRecord.TemperatureCelsius,
            telemetryRecord.PressureBar,
            telemetryRecord.HumidityPercentage,
            telemetryRecord.RecordedAtUtc);
    }
}
