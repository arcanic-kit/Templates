using Microsoft.EntityFrameworkCore;
using VerticalSlice.WebApi.Domain.Orders;
using VerticalSlice.WebApi.Domain.Products;

namespace VerticalSlice.WebApi.Infrastructure.Persistence;

/// <summary>
/// The application's EF Core context. Commands change data through the repositories and the unit of work, which work
/// on this context; queries read it directly (untracked), projecting straight into their response.
/// Each entity's mapping is in its own class under Configurations/.
/// </summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}
