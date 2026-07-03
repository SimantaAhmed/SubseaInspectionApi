using System.ComponentModel.DataAnnotations;
using SubseaInspectionApi.Models;

namespace SubseaInspectionApi.Dtos;

// DTOs separate the API contract from the domain model,
// similar to serializers in Django REST Framework.

public record DiveResponse(
    int Id,
    string SiteName,
    string VehicleName,
    double MaxDepthMeters,
    DateTime StartedAtUtc,
    DateTime? EndedAtUtc,
    string Status,
    int ObservationCount);

public record DiveDetailResponse(
    int Id,
    string SiteName,
    string VehicleName,
    double MaxDepthMeters,
    DateTime StartedAtUtc,
    DateTime? EndedAtUtc,
    string Status,
    IReadOnlyList<ObservationResponse> Observations);

public class CreateDiveRequest
{
    [Required, StringLength(120, MinimumLength = 2)]
    public string SiteName { get; set; } = string.Empty;

    [Required, StringLength(80, MinimumLength = 2)]
    public string VehicleName { get; set; } = string.Empty;

    [Range(0, 11000, ErrorMessage = "Depth must be between 0 and 11,000 meters.")]
    public double MaxDepthMeters { get; set; }

    [Required]
    public DateTime StartedAtUtc { get; set; }
}

public class UpdateDiveStatusRequest
{
    [Required]
    [EnumDataType(typeof(DiveStatus))]
    public DiveStatus Status { get; set; }

    public DateTime? EndedAtUtc { get; set; }
}
