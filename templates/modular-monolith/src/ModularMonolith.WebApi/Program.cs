using System.Reflection;
using Arcanic.Endpoints;
using Arcanic.Endpoints.Health;
using Arcanic.Endpoints.Security.RateLimiting;
using Arcanic.FluentValidation;
using Arcanic.Mediator;
using Arcanic.Mediator.Abstractions.Configuration;
using Arcanic.Mediator.Command;
using Arcanic.Mediator.Event;
using Arcanic.Mediator.Query;
using Arcanic.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ModularMonolith.Catalog;
using ModularMonolith.Notifications;
using ModularMonolith.Ordering;
using ModularMonolith.Shared.Behaviors;
using ModularMonolith.Shared.Persistence;
using OpenTelemetry.Trace;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// OpenTelemetry (logs, traces, metrics over OTLP), the default health checks and resilient HTTP clients. Under the
// Aspire AppHost, everything shows up in the Aspire dashboard.
builder.AddServiceDefaults();

// Each module registers its own services (its part of the database model, its external services).
builder.AddCatalogModule();
builder.AddOrderingModule();
builder.AddNotificationsModule();

// Everything below is registered once for all the modules, by scanning their assemblies. A new module is added
// here and with its Add<Module>Module call above.
Assembly[] modules = [CatalogModule.Assembly, OrderingModule.Assembly, NotificationsModule.Assembly];

// One database for every module (an application has one Arcanic.Repository unit of work), each module in its own
// tables. The migrations are next to AppDbContext, in ModularMonolith.Shared.
var connectionString = builder.Configuration.GetConnectionString("Database")
    ?? throw new InvalidOperationException("The 'Database' connection string is not configured (see appsettings.json).");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// The unit of work, and every module's repositories, registered as their interfaces.
builder.Services.AddArcanicRepository()
    .UseEntityFrameworkCore<AppDbContext>()
    .AddRepositoriesFromAssemblies(modules)
    .AddTelemetry();

builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>();
builder.Services.AddOpenTelemetry().WithTracing(static tracing => tracing.AddEntityFrameworkCoreInstrumentation());

// The clock the handlers read, so a test can set the time.
builder.Services.TryAddSingleton(TimeProvider.System);

// One mediator for every module: it carries the HTTP use cases, the queries one module asks another through its
// contract, and the integration events. Scoped, like the unit of work and the DbContext the handlers use.
var mediator = builder.Services.AddArcanicMediator(configuration =>
    {
        configuration.MediatorLifetime = InstanceLifetime.Scoped;
        configuration.HandlerLifetime = InstanceLifetime.Scoped;
    })
    .AddPipelineBehavior(typeof(LoggingBehavior<,>));

foreach (var module in modules)
{
    mediator.AddCommands(module).AddQueries(module).AddEvents(module);
}

mediator.AddTelemetry();

// The modules' endpoints and validators are internal, like the rest of each module: scan internal types too.
builder.Services.AddArcanicEndpoints(options => options.IncludeInternalTypes = true)
    .AddEndpoints(modules)
    .AddResultMapping()
    .AddValidation()
    .AddTelemetry()
    .AddRateLimiting()
    .AddHealthEndpoints();

builder.Services
    .AddArcanicFluentValidation(options =>
    {
        options.ValidatorLifetime = ServiceLifetime.Singleton;
        options.IncludeInternalTypes = true;
    })
    .AddValidatorsFromAssemblies(modules);

builder.Services.AddOpenApi();

var app = builder.Build();

// Creates or upgrades the SQLite database. Fine for a sample and for local development; a production app applies
// migrations as a deployment step instead (a migration bundle or a SQL script).
await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    // The OpenAPI document at /openapi/v1.json and its Scalar UI at /scalar.
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseRateLimiter();

app.MapArcanicEndpoints();

app.Run();
