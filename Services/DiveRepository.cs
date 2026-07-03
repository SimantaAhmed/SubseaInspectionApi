using System.Collections.Concurrent;
using SubseaInspectionApi.Models;

namespace SubseaInspectionApi.Services;

/// <summary>
/// Abstraction over dive storage. The in-memory implementation below could be
/// swapped for an EF Core + SQL implementation without touching the controllers,
/// thanks to dependency injection.
/// </summary>
public interface IDiveRepository
{
    IReadOnlyList<Dive> GetAll(DiveStatus? status = null);
    Dive? GetById(int id);
    Dive Add(Dive dive);
    bool UpdateStatus(int id, DiveStatus status, DateTime? endedAtUtc);
    bool Delete(int id);
    Observation? AddObservation(int diveId, Observation observation);
}

public class InMemoryDiveRepository : IDiveRepository
{
    private readonly ConcurrentDictionary<int, Dive> _dives = new();
    private int _nextDiveId;
    private int _nextObservationId;

    public InMemoryDiveRepository()
    {
        // Seed data so the API is explorable immediately after startup.
        var seeded = Add(new Dive
        {
            SiteName = "Hibernia Platform - North Leg",
            VehicleName = "ROV Kraken-1",
            MaxDepthMeters = 80,
            StartedAtUtc = DateTime.UtcNow.AddHours(-3),
            Status = DiveStatus.InProgress
        });

        AddObservation(seeded.Id, new Observation
        {
            DepthMeters = 42.5,
            Category = ObservationCategory.Anomaly,
            Description = "Minor coating damage on riser clamp, no exposed metal.",
            RecordedAtUtc = DateTime.UtcNow.AddHours(-2)
        });
    }

    public IReadOnlyList<Dive> GetAll(DiveStatus? status = null) =>
        _dives.Values
            .Where(d => status is null || d.Status == status)
            .OrderByDescending(d => d.StartedAtUtc)
            .ToList();

    public Dive? GetById(int id) =>
        _dives.TryGetValue(id, out var dive) ? dive : null;

    public Dive Add(Dive dive)
    {
        dive.Id = Interlocked.Increment(ref _nextDiveId);
        _dives[dive.Id] = dive;
        return dive;
    }

    public bool UpdateStatus(int id, DiveStatus status, DateTime? endedAtUtc)
    {
        if (!_dives.TryGetValue(id, out var dive)) return false;
        dive.Status = status;
        if (endedAtUtc is not null) dive.EndedAtUtc = endedAtUtc;
        return true;
    }

    public bool Delete(int id) => _dives.TryRemove(id, out _);

    public Observation? AddObservation(int diveId, Observation observation)
    {
        if (!_dives.TryGetValue(diveId, out var dive)) return null;
        observation.Id = Interlocked.Increment(ref _nextObservationId);
        observation.DiveId = diveId;
        dive.Observations.Add(observation);
        return observation;
    }
}
