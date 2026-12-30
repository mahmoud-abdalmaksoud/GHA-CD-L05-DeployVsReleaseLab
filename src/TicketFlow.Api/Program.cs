using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// TODO (Milestone 1): Load runtime feature flags file "/app/config/features.json" with reloadOnChange: true
// and register Microsoft.FeatureManagement (builder.Services.AddFeatureManagement()).

// TODO (Milestone 3): Configure HostOptions.ShutdownTimeout (e.g., 25 seconds) for graceful request draining.

builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy("API process is alive"), tags: ["live"])
    .AddCheck("readiness", () => HealthCheckResult.Healthy("API is ready for traffic"), tags: ["ready"]);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();
app.UseCors();

var startedAtUtc = DateTimeOffset.UtcNow;
var appVersion = Environment.GetEnvironmentVariable("APP_VERSION") ?? "v1.0.0-local";
var appEnv = Environment.GetEnvironmentVariable("APP_ENV") ?? "local";
var releaseChannel = Environment.GetEnvironmentVariable("RELEASE_CHANNEL") ?? "stable";

var events = new[]
{
    new EventItem(1, "DevOps Summit Cairo 2026", "Tech", 120.00m, 96.00m),
    new EventItem(2, "Cloud Native Live", "Tech", 85.00m, 68.00m),
    new EventItem(3, "Symphony Under the Stars", "Concert", 150.00m, 120.00m)
};

app.MapHealthChecks("/health/live", new()
{
    Predicate = check => check.Tags.Contains("live"),
    ResponseWriter = WriteHealthJson
});

app.MapHealthChecks("/health/ready", new()
{
    Predicate = check => check.Tags.Contains("ready"),
    ResponseWriter = WriteHealthJson
});

app.MapGet("/api/version", () => Results.Ok(new
{
    version = appVersion,
    environment = appEnv,
    channel = releaseChannel,
    hostname = Environment.MachineName,
    startedAtUtc
}));

// TODO (Milestone 1): Expose GET /api/features returning { flashDiscounts: <bool from IFeatureManager> }
// so the Angular SPA can toggle the banner at runtime without rebuilding.

app.MapGet("/api/events", () =>
{
    // TODO (Milestone 1): Gate flashDiscountPrice behind IFeatureManager.IsEnabledAsync("FlashDiscounts").
    // Currently FlashDiscounts is ALWAYS exposed (coupled Deployment == Release!).
    var payload = events.Select(e => new
    {
        e.Id,
        e.Title,
        e.Category,
        price = e.BasePrice,
        flashDiscountActive = true,
        finalPrice = e.DiscountPrice
    });
    return Results.Ok(payload);
});

// Simulated 2-second checkout endpoint used in Milestone 3 to prove 0% dropped requests during graceful draining.
app.MapPost("/api/checkout", async (CancellationToken cancellationToken) =>
{
    var requestId = Guid.NewGuid().ToString("N")[..8];
    await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
    return Results.Ok(new
    {
        status = "confirmed",
        requestId,
        version = appVersion,
        channel = releaseChannel,
        processedAtUtc = DateTimeOffset.UtcNow
    });
});

app.Run();

static Task WriteHealthJson(HttpContext context, HealthReport report)
{
    context.Response.ContentType = "application/json";
    var json = JsonSerializer.Serialize(new
    {
        status = report.Status.ToString(),
        checks = report.Entries.Select(e => new { name = e.Key, status = e.Value.Status.ToString() })
    });
    return context.Response.WriteAsync(json);
}

public record EventItem(int Id, string Title, string Category, decimal BasePrice, decimal DiscountPrice);

public partial class Program { }
