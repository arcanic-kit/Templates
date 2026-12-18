using Arcanic.Repository;
using Microsoft.EntityFrameworkCore;
using ModularMonolith.Catalog.Domain.Products;
using ModularMonolith.Shared.Persistence;

namespace ModularMonolith.Catalog.Infrastructure.Persistence.Repositories;

// GetByIdAsync, AddAsync, Update and Remove come from EfCoreRepository; only the product's own queries are here.
// Like the whole module, internal: the host registers it by scanning the module's assembly.
internal sealed class ProductRepository(AppDbContext dbContext)
    : EfCoreRepository<AppDbContext, Product, Guid>(dbContext), IProductRepository
{
    public Task<bool> SkuExistsAsync(string sku, CancellationToken cancellationToken = default) =>
        Set.AnyAsync(product => product.Sku == sku, cancellationToken);
}
