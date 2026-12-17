using Arcanic.Repository;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Trace;
using VerticalSlice.WebApi.Common.Email;
using VerticalSlice.WebApi.Infrastructure.Email;
using VerticalSlice.WebApi.Infrastructure.Persistence;

namespace VerticalSlice.WebApi.Infrastructure;

/// <summary>Registers the database, the repositories and the outside world's services. Called by Program.cs.</summary>
public static class InfrastructureExtensions
{
    public const string ConnectionStringName = "Database";

    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException($"The '{ConnectionStringName}' connection string is not configured (see appsettings.json).");

        // The application registers its DbContext; Arcanic.Repository adds the unit of work over it. Query slices
        // inject AppDbContext itself.
        builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

        // The unit of work and every repository of this assembly, registered as their interfaces. Repositories stage
        // changes in the request's AppDbContext and IUnitOfWork.SaveChangesAsync saves them. AddTelemetry adds a span
        // and a duration metric for every repository call and save.
        builder.Services.AddArcanicRepository()
            .UseEntityFrameworkCore<AppDbContext>()
            .AddRepositoriesFromAssemblyContaining<AppDbContext>()
            .AddTelemetry();

        // The email sender IEmailSender resolves to. Stateless, so one instance serves every request.
        builder.Services.AddSingleton<IEmailSender, LoggingEmailSender>();

        // /health reports the database too (Arcanic.Endpoints.Health answers it from the registered checks).
        builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>();

        // A span for every SQL command, under the repository's or the query handler's span.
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
