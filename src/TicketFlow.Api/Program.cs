using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.FeatureManagement;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("/app/config/features.json", optional: true, reloadOnChange: true);
builder.Services.AddFeatureManagement();

builder.Services.Configure<HostOptions>(options =>
{
    options.ShutdownTimeout = TimeSpan.FromSeconds(25);
});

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

app.MapGet("/api/features", async (IFeatureManager fm) => Results.Ok(new
{
    flashDiscounts = await fm.IsEnabledAsync("FlashDiscounts")
}));

app.MapGet("/api/events", async (IFeatureManager fm) =>
{
    var enabled = await fm.IsEnabledAsync("FlashDiscounts");
    var payload = events.Select(e => new
    {
        e.Id,
        e.Title,
        e.Category,
        price = e.BasePrice,
        flashDiscountActive = enabled,
        finalPrice = enabled ? e.DiscountPrice : e.BasePrice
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
