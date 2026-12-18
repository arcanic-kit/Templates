using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModularMonolith.Shared.Persistence;

namespace ModularMonolith.Ordering;

/// <summary>
/// The Ordering module's entry point: the only public type of the module. The host calls
/// <see cref="AddOrderingModule"/>, and scans <see cref="Assembly"/> for the module's endpoints, validators, handlers
/// and repositories.
/// </summary>
public static class OrderingModule
{
    public static System.Reflection.Assembly Assembly => typeof(OrderingModule).Assembly;

    public static IHostApplicationBuilder AddOrderingModule(this IHostApplicationBuilder builder)
    {
        builder.Services.AddSingleton<IModuleModel, OrderingModel>();

        return builder;
    }

    // The module's tables (ordering_*), added to the shared AppDbContext.
    private sealed class OrderingModel : IModuleModel
    {
        public void Configure(ModelBuilder modelBuilder) =>
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly);
    }
}
