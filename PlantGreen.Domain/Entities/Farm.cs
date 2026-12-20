using System;
using System.Collections.Generic;

namespace PlantGreen.Domain.Entities;

//* Used to Store the farm and its details
public class Farm
{
    public int FarmId { get; set; }
    public int OwnerId { get; set; }
    public int? AgronomistId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string? DashboardLayout { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public ICollection<Zone> Zones { get; set; } = new List<Zone>();
    public ICollection<EdgeNode> EdgeNodes { get; set; } = new List<EdgeNode>();
    public ICollection<Alert> Alerts { get; set; } = new List<Alert>();
}
