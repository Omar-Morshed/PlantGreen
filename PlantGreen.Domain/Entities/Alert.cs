using PlantGreen.Domain.Enums;

namespace PlantGreen.Domain.Entities;

//* Used to store the Alert Info
public class Alert
{
    public int AlertId { get; set; }
    public int FarmId { get; set; }
    public int? ZoneId { get; set; }

    public AlertType Type { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsResolved { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public Farm Farm { get; set; } = null!;
    public Zone? Zone { get; set; }
}
