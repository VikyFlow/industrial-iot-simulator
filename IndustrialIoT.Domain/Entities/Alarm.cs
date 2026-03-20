namespace IndustrialIoT.Domain.Entities;

public class Alarm
{
    public Guid Id { get; set; }

    public Guid DeviceId { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public bool IsAcknowledged { get; set; }

    public DateTime TriggeredAtUtc { get; set; }

    public DateTime? AcknowledgedAtUtc { get; set; }
}
