namespace PlantGreen.Domain.Entities;

public class Zone
{
    //* Primary Key
    public int ZoneId { get; set; }

    //* Unique key is (FarmId, MuxChannel)
    public int FarmId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string CropType { get; set; } = string.Empty;
    public int MuxChannel { get; set; } // 0 to 15

    public float MinMoisture { get; set; } = 30.0f;
    public float MaxMoisture { get; set; } = 70.0f;
    public bool IsPumpOn { get; set; }
    public bool IsPendingSync { get; set; }
    public DateTime? LastSyncedAt { get; set; }

    // Navigation Properties
    public Farm Farm { get; set; } = null!;
    public ICollection<ZoneTelemetryLog> TelemetryLogs { get; set; } = new List<ZoneTelemetryLog>();
    public ICollection<Alert> Alerts { get; set; } = new List<Alert>();

    // Domain Behavior
    public void UpdateThresholds(float min, float max)
    {
        if (min < 0 || max > 100 || min >= max)
            throw new ArgumentException("Moisture thresholds must satisfy 0 <= min < max <= 100.");

        MinMoisture = min;
        MaxMoisture = max;
        IsPendingSync = true;
    }

    public void MarkSyncCompleted()
    {
        IsPendingSync = false;
        LastSyncedAt = DateTime.UtcNow;
    }
}
