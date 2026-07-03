using System.ComponentModel.DataAnnotations;
using SubseaInspectionApi.Models;

namespace SubseaInspectionApi.Dtos;

public record ObservationResponse(
    int Id,
    int DiveId,
    double DepthMeters,
    string Category,
    string Description,
    DateTime RecordedAtUtc);

public class CreateObservationRequest
{
    [Range(0, 11000)]
    public double DepthMeters { get; set; }

    [Required]
    [EnumDataType(typeof(ObservationCategory))]
    public ObservationCategory Category { get; set; }

    [Required, StringLength(500, MinimumLength = 3)]
    public string Description { get; set; } = string.Empty;
}
