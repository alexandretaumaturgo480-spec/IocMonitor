using IocMonitor.Domain.Base.Domain;

namespace IocMonitor.Domain.Entities;

public class DeviceEntity
{
    public Guid DeviceId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string DeviceType { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public Dictionary<string, string> Properties { get; set; } = new();

    public DeviceStatus Status { get; set; }
    public string StatusReason { get; set; } = string.Empty;
    public DateTimeOffset LastSeen { get; set; }
    public DateTimeOffset LastStatusChange { get; set; }
    public bool IsOnline => Status == DeviceStatus.Online &&
                          DateTimeOffset.UtcNow.Subtract(LastSeen) < TimeSpan.FromMinutes(5);

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public void UpdateStatus(DeviceStatus newStatus, string reason = "")
    {
        if (Status != newStatus)
        {
            Status = newStatus;
            StatusReason = reason;
            LastStatusChange = DateTimeOffset.UtcNow;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }

    public void UpdateLastSeen()
    {
        LastSeen = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;

        if (Status == DeviceStatus.Offline)
        {
            UpdateStatus(DeviceStatus.Online, "Device came back online");
        }
    }
}

public enum DeviceStatus
{
    Unknown = 0,
    Online = 1,
    Offline = 2,
    Maintenance = 3,
    Error = 4,
    Decommissioned = 5
}