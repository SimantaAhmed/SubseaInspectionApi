# Subsea Inspection Log API

A REST API for logging subsea inspection dives (ROV deployments) and the observations recorded during them. Built with ASP.NET Core 8 and C#.

I built this to get hands-on with the Microsoft web stack after working with Django REST Framework, and because subsea inspection is a domain I find genuinely interesting. The concepts map closely: EF-style entities ↔ Django models, DTOs ↔ serializers, controllers ↔ viewsets, and ASP.NET's built-in model validation ↔ serializer validation.

## Running it

Requires the .NET 8 SDK.

```bash
dotnet run
```

The API starts with one seeded dive so every endpoint is explorable immediately.

## Endpoints

| Method | Route | Description |
|---|---|---|
| GET | `/api/dives` | List all dives. Optional filter: `?status=InProgress` |
| GET | `/api/dives/{id}` | Dive detail, including its observations |
| POST | `/api/dives` | Create a dive |
| PATCH | `/api/dives/{id}/status` | Update dive status (e.g. mark Completed with an end time) |
| DELETE | `/api/dives/{id}` | Delete a dive |
| POST | `/api/dives/{id}/observations` | Record an observation against a dive |

### Example

```bash
curl -X POST http://localhost:5088/api/dives \
  -H "Content-Type: application/json" \
  -d '{
    "siteName": "White Rose FPSO Mooring",
    "vehicleName": "ROV Kraken-2",
    "maxDepthMeters": 120,
    "startedAtUtc": "2026-07-02T14:00:00Z"
  }'
```

```bash
curl -X POST http://localhost:5088/api/dives/1/observations \
  -H "Content-Type: application/json" \
  -d '{
    "depthMeters": 42.5,
    "category": "Anomaly",
    "description": "Minor coating damage on riser clamp, no exposed metal."
  }'
```

Invalid input returns a standard RFC 9110 problem-details response with field-level errors, handled automatically by `[ApiController]` and data annotations.

## Design notes

- **Repository pattern with DI.** Controllers depend on `IDiveRepository`, not the storage implementation. The current implementation is a thread-safe in-memory store (`ConcurrentDictionary`), which keeps the project dependency-free and instantly runnable. Swapping in EF Core + SQL would only require a new implementation and one line in `Program.cs`.
- **DTOs separate the API contract from domain models.** Response records shape output (e.g. enums serialized as strings, observation counts on list views); request classes carry validation attributes.
- **Nested resource routing.** Observations belong to a dive, so they are created through `/api/dives/{id}/observations` rather than a flat top-level route.

## Possible next steps

- Persist with EF Core + SQLite
- Add Swagger UI (`Swashbuckle.AspNetCore`) for interactive docs
- Unit tests for the repository and integration tests with `WebApplicationFactory`
- Pagination on the dive list
