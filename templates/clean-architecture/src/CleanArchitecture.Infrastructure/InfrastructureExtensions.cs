using Arcanic.Repository;
using CleanArchitecture.Application.Common.Email;
using CleanArchitecture.Infrastructure.Email;
using CleanArchitecture.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry.Trace;

namespace CleanArchitecture.Infrastructure;

/// <summary>Registers the Infrastructure layer's services. Each layer has one such method, called by Program.cs.</summary>
public static class InfrastructureExtensions
{
    public const string ConnectionStringName = "Database";

    public static IHostApplicationBuilder AddInfrastructureServices(this IHostApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException($"The '{ConnectionStringName}' connection string is not configured (see appsettings.json).");

        // The application registers its DbContext; Arcanic.Repository adds the unit of work over it.
        builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

        // The unit of work and every repository of this assembly, registered as their interfaces. Write repositories
        // stage changes in the request's AppDbContext and IUnitOfWork.SaveChangesAsync saves them; read repositories
        // read untracked. AddTelemetry adds a span and a duration metric for every repository call and save.
        builder.Services.AddArcanicRepository()
            .UseEntityFrameworkCore<AppDbContext>()
            .AddRepositoriesFromAssemblyContaining<AppDbContext>()
            .AddTelemetry();

        // The email sender the Application's IEmailSender resolves to. Stateless, so one instance serves every request.
        builder.Services.AddSingleton<IEmailSender, LoggingEmailSender>();

        // /health reports the database too (Arcanic.Endpoints.Health answers it from the registered checks).
        builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>();

        // A span for every SQL command, under the repository's span. EF Core's instrumentation belongs here, next to
        // EF Core; the rest of the OpenTelemetry setup is in the service defaults.
        builder.Services.AddOpenTelemetry().WithTracing(static tracing => tracing.AddEntityFrameworkCoreInstrumentation());

        return builder;
    }

    /// <summary>
    /// Applies the pending migrations, creating the SQLite database on the first run. Fine for a sample and for
    /// local development; a production app applies migrations as a deployment step instead (a migration bundle or a
    /// SQL script), so instances starting together never race to migrate.
    /// </summary>
    public static async Task MigrateDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync(cancellationToken);
    }
}
