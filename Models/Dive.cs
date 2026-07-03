namespace SubseaInspectionApi.Models;

/// <summary>
/// A single subsea inspection dive (e.g. an ROV deployment).
/// </summary>
public class Dive
{
    public int Id { get; set; }
    public string SiteName { get; set; } = string.Empty;
    public string VehicleName { get; set; } = string.Empty;
    public double MaxDepthMeters { get; set; }
    public DateTime StartedAtUtc { get; set; }
    public DateTime? EndedAtUtc { get; set; }
    public DiveStatus Status { get; set; } = DiveStatus.Planned;
    public List<Observation> Observations { get; set; } = new();
}

public enum DiveStatus
{
    Planned,
    InProgress,
    Completed,
    Aborted
}
