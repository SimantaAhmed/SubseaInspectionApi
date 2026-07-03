using Microsoft.AspNetCore.Mvc;
using SubseaInspectionApi.Dtos;
using SubseaInspectionApi.Models;
using SubseaInspectionApi.Services;

namespace SubseaInspectionApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DivesController : ControllerBase
{
    private readonly IDiveRepository _repository;

    public DivesController(IDiveRepository repository)
    {
        _repository = repository;
    }

    /// <summary>GET /api/dives?status=InProgress</summary>
    [HttpGet]
    public ActionResult<IEnumerable<DiveResponse>> GetAll([FromQuery] DiveStatus? status)
    {
        var dives = _repository.GetAll(status).Select(ToSummary);
        return Ok(dives);
    }

    /// <summary>GET /api/dives/1</summary>
    [HttpGet("{id:int}")]
    public ActionResult<DiveDetailResponse> GetById(int id)
    {
        var dive = _repository.GetById(id);
        return dive is null ? NotFound() : Ok(ToDetail(dive));
    }

    /// <summary>POST /api/dives</summary>
    [HttpPost]
    public ActionResult<DiveDetailResponse> Create(CreateDiveRequest request)
    {
        var dive = _repository.Add(new Dive
        {
            SiteName = request.SiteName,
            VehicleName = request.VehicleName,
            MaxDepthMeters = request.MaxDepthMeters,
            StartedAtUtc = request.StartedAtUtc,
            Status = DiveStatus.Planned
        });

        return CreatedAtAction(nameof(GetById), new { id = dive.Id }, ToDetail(dive));
    }

    /// <summary>PATCH /api/dives/1/status</summary>
    [HttpPatch("{id:int}/status")]
    public IActionResult UpdateStatus(int id, UpdateDiveStatusRequest request)
    {
        var updated = _repository.UpdateStatus(id, request.Status, request.EndedAtUtc);
        return updated ? NoContent() : NotFound();
    }

    /// <summary>DELETE /api/dives/1</summary>
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) =>
        _repository.Delete(id) ? NoContent() : NotFound();

    /// <summary>POST /api/dives/1/observations</summary>
    [HttpPost("{id:int}/observations")]
    public ActionResult<ObservationResponse> AddObservation(int id, CreateObservationRequest request)
    {
        var observation = _repository.AddObservation(id, new Observation
        {
            DepthMeters = request.DepthMeters,
            Category = request.Category,
            Description = request.Description,
            RecordedAtUtc = DateTime.UtcNow
        });

        if (observation is null) return NotFound();

        return CreatedAtAction(nameof(GetById), new { id }, ToObservation(observation));
    }

    private static DiveResponse ToSummary(Dive d) => new(
        d.Id, d.SiteName, d.VehicleName, d.MaxDepthMeters,
        d.StartedAtUtc, d.EndedAtUtc, d.Status.ToString(), d.Observations.Count);

    private static DiveDetailResponse ToDetail(Dive d) => new(
        d.Id, d.SiteName, d.VehicleName, d.MaxDepthMeters,
        d.StartedAtUtc, d.EndedAtUtc, d.Status.ToString(),
        d.Observations.Select(ToObservation).ToList());

    private static ObservationResponse ToObservation(Observation o) => new(
        o.Id, o.DiveId, o.DepthMeters, o.Category.ToString(), o.Description, o.RecordedAtUtc);
}
