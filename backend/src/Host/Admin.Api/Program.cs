using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Threading.RateLimiting;
using Admin.Api.Health;
using Admin.Api.OpenApi;
using Admin.BuildingBlocks.Application;
using Admin.BuildingBlocks.Presentation;
using Admin.Modules.Users.Domain;
using Admin.Modules.Users.Infrastructure;
using FluentValidation;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, logger) => logger
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext());

// ---- Cross-cutting ----
// Language of FluentValidation's built-in messages (custom messages are written in Persian directly).
ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("fa");

// API docs (OpenAPI + Scalar) and the health dashboard. Enabled in Development; keep off (or protected) in production.
var devTools = builder.Configuration.GetValue<bool>("DevTools:Enabled");

// Behind a reverse proxy / the Next.js BFF the real client IP arrives in X-Forwarded-For.
// Only proxies listed in ForwardedHeaders:KnownProxies (plus loopback) are trusted; rate limiting then works per real client.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.ForwardLimit = 1;
    foreach (var proxy in builder.Configuration.GetSection("ForwardedHeaders:KnownProxies").Get<string[]>() ?? [])
    {
        options.KnownProxies.Add(IPAddress.Parse(proxy));
    }
});

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddOpenApi(options => options.AddDocumentTransformer<ApiDocumentTransformer>());

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(allowedOrigins)
    .AllowAnyHeader()
    .AllowAnyMethod()));

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy(RateLimitPolicies.Auth, httpContext => RateLimitPartition.GetFixedWindowLimiter(
        httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});

// Modules add their own dependency checks (tag "ready"); the API itself is the "live" check.
builder.Services.AddHealthChecks()
    .AddCheck(
        "api",
        () => HealthCheckResult.Healthy("سرویس در حال اجراست.", new Dictionary<string, object>
        {
            ["environment"] = builder.Environment.EnvironmentName,
            ["version"] = typeof(Program).Assembly.GetName().Version?.ToString() ?? "unknown",
            ["uptime"] = (DateTime.UtcNow - Process.GetCurrentProcess().StartTime.ToUniversalTime()).ToString(@"d\.hh\:mm\:ss"),
        }),
        tags: ["live"]);

// ---- Modules (add new modules here) ----
builder.Services.AddApplication(Admin.Modules.Users.Application.AssemblyReference.Assembly);
builder.Services.AddUsersModule(builder.Configuration);
builder.Services.AddEndpoints(Admin.Modules.Users.Presentation.AssemblyReference.Assembly);

var app = builder.Build();

app.UseForwardedHeaders();
app.UseExceptionHandler();
app.UseSerilogRequestLogging();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

if (devTools)
{
    app.MapOpenApi();                                                     // /openapi/v1.json
    app.MapScalarApiReference(options => options.WithTitle("Admin API")); // /scalar
}

app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseMiddleware<TenantResolutionMiddleware>();
app.UseAuthorization();

app.MapEndpoints(app.MapGroup("api/v1"));

// ---- Health ----
// /health/live  : process is up (no dependencies)          -> for liveness probes
// /health/ready : dependencies (database, ...) are usable   -> for readiness probes / load balancers
// /health       : full report with details                  -> open when DevTools are on, otherwise SuperAdmin only
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live"),
    ResponseWriter = HealthResponses.WriteMinimal,
}).AllowAnonymous();

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
    ResponseWriter = HealthResponses.WriteMinimal,
}).AllowAnonymous();

var detailedHealth = app.MapHealthChecks("/health", new HealthCheckOptions { ResponseWriter = HealthResponses.WriteDetailed });
if (devTools)
{
    detailedHealth.AllowAnonymous();
    app.MapGet("/health/ui", () => Results.Content(HealthUiPage.Html, "text/html; charset=utf-8"))
        .AllowAnonymous()
        .ExcludeFromDescription();
}
else
{
    detailedHealth.RequireAuthorization(policy => policy.RequireRole(Roles.SuperAdmin));
}

await app.Services.InitializeUsersModuleAsync();

await app.RunAsync();

// Needed by WebApplicationFactory in integration tests.
public partial class Program;
