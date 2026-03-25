namespace IndustrialIoT.Domain.Entities;

public class Device
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string SerialNumber { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public global::IndustrialIoT.Domain.Enums.DeviceStatus Status { get; set; } = global::IndustrialIoT.Domain.Enums.DeviceStatus.Offline;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? LastSeenAtUtc { get; set; }
}
