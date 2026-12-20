namespace PlantGreen.Domain.Entities;

public class ZoneTelemetryLog
{
    //* ليه هنا ال logId عبارة عن Long ? .. وهل اخليه هو بس اللي PK ولا ادخل معاه ال ZoneId ك Composite PK ?
    public long LogId { get; set; }
    public int ZoneId { get; set; }

    public float MoisturePercent { get; set; }
    public bool PumpState { get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

    // Navigation Property
    public Zone Zone { get; set; } = null!;
}
