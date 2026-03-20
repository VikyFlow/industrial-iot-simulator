namespace IndustrialIoT.Application.Contracts;

public class TelemetryRequest
{
    public Guid DeviceId { get; set; }

    public decimal TemperatureCelsius { get; set; }

    public decimal PressureBar { get; set; }

    public decimal HumidityPercentage { get; set; }

    public DateTime RecordedAtUtc { get; set; }
}
