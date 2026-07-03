namespace SubseaInspectionApi.Models;

/// <summary>
/// Something noted during a dive: an anomaly, a marine life sighting,
/// an equipment reading, etc. Belongs to exactly one dive.
/// </summary>
public class Observation
{
    public int Id { get; set; }
    public int DiveId { get; set; }
    public double DepthMeters { get; set; }
    public ObservationCategory Category { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime RecordedAtUtc { get; set; }
}

public enum ObservationCategory
{
    Anomaly,
    MarineLife,
    Structure,
    EquipmentReading,
    Other
}
