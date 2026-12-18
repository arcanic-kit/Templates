using Microsoft.EntityFrameworkCore;

namespace ModularMonolith.Shared.Persistence;

/// <summary>
/// The application's one EF Core context, under the Arcanic.Repository unit of work (an application has one database
/// session). It has no DbSet of its own: each module contributes its entities through an <see cref="IModuleModel"/>,
/// names its tables with its own prefix (<c>catalog_</c>, <c>ordering_</c>), and reads them with
/// <c>Set&lt;TEntity&gt;()</c>. A module can't reach another module's tables, because it can't reference their entity types.
/// </summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options, IEnumerable<IModuleModel> modules) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        foreach (var module in modules)
        {
            module.Configure(modelBuilder);
        }
    }
}
