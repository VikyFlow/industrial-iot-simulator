namespace IndustrialIoT.Domain.Entities;

public class TelemetryRecord
{
    public Guid Id { get; set; }

    public Guid DeviceId { get; set; }

    public decimal TemperatureCelsius { get; set; }

    public decimal PressureBar { get; set; }

    public decimal HumidityPercentage { get; set; }

    public DateTime RecordedAtUtc { get; set; }
}
