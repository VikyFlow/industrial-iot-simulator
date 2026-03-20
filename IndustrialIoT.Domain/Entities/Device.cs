using IndustrialIoT.Domain.Enums;

namespace IndustrialIoT.Domain.Entities;

public class Device
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string SerialNumber { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public DeviceStatus Status { get; set; } = DeviceStatus.Offline;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? LastSeenAtUtc { get; set; }
}
