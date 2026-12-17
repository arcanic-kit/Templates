using Arcanic.Endpoints;
using Arcanic.Endpoints.Health;
using Arcanic.Endpoints.Security.RateLimiting;
using Arcanic.FluentValidation;
using CleanArchitecture.Application;
using CleanArchitecture.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// OpenTelemetry (logs, traces, metrics over OTLP), the default health checks and resilient HTTP clients. Under the
// Aspire AppHost, everything shows up in the Aspire dashboard.
builder.AddServiceDefaults();

// Each layer registers its own services, inner layers first.
builder.AddApplicationServices();
builder.AddInfrastructureServices();

// Every endpoint of this assembly (one class per endpoint, found by scanning), plus the add-ons:
// - AddResultMapping: an endpoint returns Result / Result<T>; a success is written as a 200 ApiResponse envelope, a
//   failure with the status of its ErrorType (Validation 400, NotFound 404, Conflict 409, ...).
// - AddValidation: a request that has a validator is validated before its endpoint runs (400 when invalid).
// - AddTelemetry: a span and a duration metric for every endpoint call; the mediator's spans nest under it.
// - AddRateLimiting: request and write limits per caller, answered with a 429 in the same envelope.
// - AddHealthEndpoints: GET /health (every check, the database's included) and /alive (the "live" checks only).
builder.Services.AddArcanicEndpoints()
    .AddEndpointsFromAssemblyContaining<Program>()
    .AddResultMapping()
    .AddValidation()
    .AddTelemetry()
    .AddRateLimiting()
    .AddHealthEndpoints();

// Request validators are stateless, so one instance of each serves every request.
builder.Services
    .AddArcanicFluentValidation(options => options.ValidatorLifetime = ServiceLifetime.Singleton)
    .AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddOpenApi();

var app = builder.Build();

// Creates or upgrades the SQLite database. See MigrateDatabaseAsync for why a production app does this elsewhere.
await app.Services.MigrateDatabaseAsync();

if (app.Environment.IsDevelopment())
{
    // The OpenAPI document at /openapi/v1.json and its Scalar UI at /scalar.
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseRateLimiter();

app.MapArcanicEndpoints();

app.Run();
