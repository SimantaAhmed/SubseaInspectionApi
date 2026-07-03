using System.Text.Json.Serialization;
using SubseaInspectionApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        // Serialize enums as strings ("InProgress") instead of integers.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Singleton because the in-memory store IS the data for the app's lifetime.
// An EF Core-backed implementation would be registered as Scoped instead.
builder.Services.AddSingleton<IDiveRepository, InMemoryDiveRepository>();

var app = builder.Build();

app.MapControllers();

app.Run();
