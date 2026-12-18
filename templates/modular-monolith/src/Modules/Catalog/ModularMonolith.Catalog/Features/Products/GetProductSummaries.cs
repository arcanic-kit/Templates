using Arcanic.Mediator.Query.Abstractions.Handler;
using Arcanic.Result;
using Microsoft.EntityFrameworkCore;
using ModularMonolith.Catalog.Contracts;
using ModularMonolith.Catalog.Domain.Products;
using ModularMonolith.Shared.Persistence;

namespace ModularMonolith.Catalog.Features.Products;

// A slice without an endpoint: it answers the other modules. Its query and answer are public, in
// ModularMonolith.Catalog.Contracts; the handler stays internal, so Catalog can change how it stores products
// without changing any other module.
internal sealed class GetProductSummariesHandler(AppDbContext dbContext)
    : IQueryHandler<GetProductSummariesQuery, Result<IReadOnlyList<ProductSummary>>>
{
    public async Task<Result<IReadOnlyList<ProductSummary>>> HandleAsync(GetProductSummariesQuery query, CancellationToken cancellationToken = default)
    {
        var products = await dbContext.Set<Product>()
            .Where(product => query.Ids.Contains(product.Id))
            .Select(static product => new ProductSummary(product.Id, product.Name, product.Price, product.IsActive))
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<ProductSummary>>(products);
    }
}
