using Arcanic.Repository;
using Microsoft.EntityFrameworkCore;
using VerticalSlice.WebApi.Domain.Products;

namespace VerticalSlice.WebApi.Infrastructure.Persistence.Repositories;

// GetByIdAsync, AddAsync, Update and Remove come from EfCoreRepository; only the product's own queries are here.
// Internal: the slices only see IProductRepository, which AddRepositoriesFromAssemblyContaining registers.
internal sealed class ProductRepository(AppDbContext dbContext)
    : EfCoreRepository<AppDbContext, Product, Guid>(dbContext), IProductRepository
{
    public Task<bool> SkuExistsAsync(string sku, CancellationToken cancellationToken = default) =>
        Set.AnyAsync(product => product.Sku == sku, cancellationToken);

    public async Task<IReadOnlyList<Product>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default) =>
        await Set.Where(product => ids.Contains(product.Id)).ToListAsync(cancellationToken);
}
