using Arcanic.Repository;
using CleanArchitecture.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Persistence.Repositories.Products;

// GetByIdAsync, AddAsync, Update and Remove come from EfCoreRepository; only the product's own queries are here.
// Internal: the other layers only see IProductRepository, which AddRepositoriesFromAssemblyContaining registers.
internal sealed class ProductRepository(AppDbContext dbContext)
    : EfCoreRepository<AppDbContext, Product, Guid>(dbContext), IProductRepository
{
    public Task<bool> SkuExistsAsync(string sku, CancellationToken cancellationToken = default) =>
        Set.AnyAsync(product => product.Sku == sku, cancellationToken);
}
