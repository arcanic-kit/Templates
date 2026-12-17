using Arcanic.Endpoints;
using Arcanic.Endpoints.Health;
using Arcanic.Endpoints.Security.RateLimiting;
using Arcanic.FluentValidation;
using Arcanic.Mediator;
using Arcanic.Mediator.Abstractions.Configuration;
using Arcanic.Mediator.Command;
using Arcanic.Mediator.Event;
using Arcanic.Mediator.Query;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Scalar.AspNetCore;
using VerticalSlice.WebApi.Common.Behaviors;
using VerticalSlice.WebApi.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// OpenTelemetry (logs, traces, metrics over OTLP), the default health checks and resilient HTTP clients. Under the
// Aspire AppHost, everything shows up in the Aspire dashboard.
builder.AddServiceDefaults();

// The database, the repositories and the email sender.
builder.AddInfrastructure();

// The clock the handlers read, so a test can set the time.
builder.Services.TryAddSingleton(TimeProvider.System);

// Every slice's command, query and event handler, found by scanning this assembly. Scoped, like the unit of work and
// the DbContext the handlers use: one of each per request.
var assembly = typeof(Program).Assembly;

builder.Services.AddArcanicMediator(configuration =>
    {
        configuration.MediatorLifetime = InstanceLifetime.Scoped;
        configuration.HandlerLifetime = InstanceLifetime.Scoped;
    })
    // Runs around every command, query and event: what every slice shares goes in a behavior, not in each slice.
    .AddPipelineBehavior(typeof(LoggingBehavior<,>))
    .AddCommands(assembly)
    .AddQueries(assembly)
    .AddEvents(assembly)
    // A span and a duration metric for every command, query and event.
    .AddTelemetry();

// Every slice's endpoint (found by scanning), plus the add-ons:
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

// Every slice's validator. They're stateless, so one instance of each serves every request.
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
