namespace IndustrialIoT.Domain.Entities;

public class DeviceStatus
{
    public Guid DeviceId { get; set; }

    public decimal TemperatureCelsius { get; set; }

    public decimal PressureBar { get; set; }

    public decimal HumidityPercentage { get; set; }

    public DateTime LastUpdatedUtc { get; set; }
}
