using PlantGreen.Domain.Enums;

namespace PlantGreen.Domain.Entities;

//* Used to monitor the ESP32 Heartbeat
public class EdgeNode
{
    public string DeviceId { get; set; } = string.Empty; // MAC Address or Serial ID
    public int FarmId { get; set; }

    public NodeStatus Status { get; set; } = NodeStatus.Offline;
    public float TankLevel { get; set; }
    public DateTime LastHeartbeat { get; set; } = DateTime.UtcNow;
    public string FirmwareVersion { get; set; } = "1.0.0";

    // Navigation Property
    public Farm Farm { get; set; } = null!;

    // Domain Behavior
    public void RecordHeartbeat(float currentTankLevel)
    {
        TankLevel = currentTankLevel;
        Status = NodeStatus.Online;
        LastHeartbeat = DateTime.UtcNow;
    }

    public void MarkOffline()
    {
        Status = NodeStatus.Offline;
    }
}
