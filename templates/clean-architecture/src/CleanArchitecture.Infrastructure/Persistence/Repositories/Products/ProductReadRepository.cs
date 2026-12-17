using Arcanic.Repository;
using CleanArchitecture.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Persistence.Repositories.Products;

// Query is already untracked (AsNoTracking); GetByIdAsync, ExistsAsync and CountAsync come from EfCoreReadRepository.
internal sealed class ProductReadRepository(AppDbContext dbContext)
    : EfCoreReadRepository<AppDbContext, Product, Guid>(dbContext), IProductReadRepository
{
    public async Task<IReadOnlyList<Product>> SearchAsync(string? name, int skip, int take, CancellationToken cancellationToken = default)
    {
        var products = Query;

        if (!string.IsNullOrWhiteSpace(name))
        {
            var lowerName = name.Trim().ToLowerInvariant();
            products = products.Where(product => product.Name.ToLower().Contains(lowerName));
        }

        return await products
            .OrderBy(static product => product.Name)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default) =>
        await Query.Where(product => ids.Contains(product.Id)).ToListAsync(cancellationToken);
}
