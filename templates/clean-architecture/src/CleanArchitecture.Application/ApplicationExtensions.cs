using System.Reflection;
using Arcanic.Mediator;
using Arcanic.Mediator.Abstractions.Configuration;
using Arcanic.Mediator.Command;
using Arcanic.Mediator.Event;
using Arcanic.Mediator.Query;
using CleanArchitecture.Application.Common.Behaviors;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace CleanArchitecture.Application;

/// <summary>Registers the Application layer's services. Each layer has one such method, called by Program.cs.</summary>
public static class ApplicationExtensions
{
    public static IHostApplicationBuilder AddApplicationServices(this IHostApplicationBuilder builder)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // The clock the handlers read, so a test can set the time.
        builder.Services.TryAddSingleton(TimeProvider.System);

        // Scoped, like the unit of work and the DbContext the handlers use: one of each per request.
        builder.Services.AddArcanicMediator(configuration =>
            {
                configuration.MediatorLifetime = InstanceLifetime.Scoped;
                configuration.HandlerLifetime = InstanceLifetime.Scoped;
            })
            // Runs around every command, query and event of this assembly.
            .AddPipelineBehavior(typeof(LoggingBehavior<,>))
            .AddCommands(assembly)
            .AddQueries(assembly)
            .AddEvents(assembly)
            // A span and a duration metric for every command, query and event, exported by the OpenTelemetry setup
            // of the service defaults (CleanArchitecture.ServiceDefaults).
            .AddTelemetry();

        return builder;
    }
}
