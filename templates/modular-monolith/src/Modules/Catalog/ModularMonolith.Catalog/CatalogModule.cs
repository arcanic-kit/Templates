using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModularMonolith.Shared.Persistence;

namespace ModularMonolith.Catalog;

/// <summary>
/// The Catalog module's entry point: the only public type of the module. The host calls
/// <see cref="AddCatalogModule"/>, and scans <see cref="Assembly"/> for the module's endpoints, validators, handlers
/// and repositories.
/// </summary>
public static class CatalogModule
{
    public static System.Reflection.Assembly Assembly => typeof(CatalogModule).Assembly;

    public static IHostApplicationBuilder AddCatalogModule(this IHostApplicationBuilder builder)
    {
        builder.Services.AddSingleton<IModuleModel, CatalogModel>();

        return builder;
    }

    // The module's tables (catalog_*), added to the shared AppDbContext.
    private sealed class CatalogModel : IModuleModel
    {
        public void Configure(ModelBuilder modelBuilder) =>
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly);
    }
}
