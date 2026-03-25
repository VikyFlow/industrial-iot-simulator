using IndustrialIoT.Application.Contracts;
using IndustrialIoT.Application.Services;
using IndustrialIoT.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace IndustrialIoT.Infrastructure.Services;

public class TelemetryIngestionService : ITelemetryIngestionService
{
    
    // These define when a value becomes "problematic".
    // In real systems these would often come from config or database.
    private const decimal TemperatureWarningThreshold = 30m;
    private const decimal PressureErrorThreshold = 1.0m;
    
    // Repository abstraction:
    // This is how we persist and retrieve data (DB or other storage).
    private readonly ITelemetryRepository _telemetryRepository;
    
    // Logger:
    // Used for observability (important in real systems to debug behavior).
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
        // STEP 1 — Map incoming request to domain entity
        // The request is just input data (DTO).
        // We convert it into a TelemetryRecord (domain entity we persist).
        var telemetryRecord = new TelemetryRecord
        {
            Id = Guid.NewGuid(),
            DeviceId = request.DeviceId,
            TemperatureCelsius = request.TemperatureCelsius,
            PressureBar = request.PressureBar,
            HumidityPercentage = request.HumidityPercentage,
            RecordedAtUtc = request.RecordedAtUtc
        };

        // STEP 2 — Save historical telemetry
        // This is "history table": it keeps ALL readings over time.
        // Think: time-series log.
        // Historical telemetry keeps every reading that arrives from the device.
        await _telemetryRepository.AddAsync(telemetryRecord, cancellationToken);

        // STEP 3 — Update current device state
        // This is NOT history.
        // This represents the latest known state of the device.
        var currentDeviceStatus = new DeviceStatus
        {
            DeviceId = request.DeviceId,
            TemperatureCelsius = request.TemperatureCelsius,
            PressureBar = request.PressureBar,
            HumidityPercentage = request.HumidityPercentage,
            LastUpdatedUtc = request.RecordedAtUtc
        };

        // Upsert = update if exists, insert if not.
        // This ensures you always have ONE row per device.
        await _telemetryRepository.UpsertDeviceStatusAsync(currentDeviceStatus, cancellationToken);

        // STEP 4 — Evaluate business rules (alarms)
        // Here we interpret the data, not just store it.
        // This is where the system becomes "intelligent".
        var alarms = EvaluateAlarms(telemetryRecord);


        // STEP 5 — Persist generated alarms
        // Each alarm represents a detected abnormal condition.
        foreach (var alarm in alarms)
        {
            await _telemetryRepository.AddAlarmAsync(alarm, cancellationToken);
        }

        // STEP 6 — Log normal telemetry flow
        // Useful for debugging and tracing what the system receives.
        _logger.LogInformation(
            "Telemetry received. DeviceId: {DeviceId}, Temperature: {TemperatureCelsius} C, Pressure: {PressureBar} bar, Humidity: {HumidityPercentage} %, RecordedAtUtc: {RecordedAtUtc}",
            telemetryRecord.DeviceId,
            telemetryRecord.TemperatureCelsius,
            telemetryRecord.PressureBar,
            telemetryRecord.HumidityPercentage,
            telemetryRecord.RecordedAtUtc);

        // STEP 7 — Log abnormal conditions
        // If alarms were generated, log them as warnings.
        if (alarms.Count > 0)
        {
            _logger.LogWarning(
                "Telemetry generated {AlarmCount} alarm(s) for DeviceId: {DeviceId}",
                alarms.Count,
                telemetryRecord.DeviceId);
        }
    }

    // This method contains the "rules engine" (very simple version).
    // It analyzes telemetry and decides if something is wrong.
    private static List<Alarm> EvaluateAlarms(TelemetryRecord telemetryRecord)
    {
        var alarms = new List<Alarm>();
        
        // DESIGN CHOICE:
        // We keep rules here (inside the service) to keep flow simple.
        // Later this could move to a dedicated "AlarmService".

      // RULE 1 — Temperature too high
        if (telemetryRecord.TemperatureCelsius > TemperatureWarningThreshold)
        {
            alarms.Add(new Alarm
            {
                Id = Guid.NewGuid(),
                DeviceId = telemetryRecord.DeviceId,

                // Severity indicates importance level
                Severity = "Warning",

                // Code is useful for machines / integrations
                Code = "TEMP_HIGH",

                // Message is human-readable
                Message = $"Temperature is above threshold ({telemetryRecord.TemperatureCelsius} C > {TemperatureWarningThreshold} C).",

                // Alarm lifecycle flags
                IsActive = true,
                IsAcknowledged = false,

                // When the issue was detected
                TriggeredAtUtc = telemetryRecord.RecordedAtUtc
            });
        }

        // RULE 2 — Pressure too low
        if (telemetryRecord.PressureBar < PressureErrorThreshold)
        {
            alarms.Add(new Alarm
            {
                Id = Guid.NewGuid(),
                DeviceId = telemetryRecord.DeviceId,
                Severity = "Error",
                Code = "PRESSURE_LOW",
                Message = $"Pressure is below threshold ({telemetryRecord.PressureBar} bar < {PressureErrorThreshold} bar).",
                IsActive = true,
                IsAcknowledged = false,
                TriggeredAtUtc = telemetryRecord.RecordedAtUtc
            });
        }

        return alarms;
    }
}
