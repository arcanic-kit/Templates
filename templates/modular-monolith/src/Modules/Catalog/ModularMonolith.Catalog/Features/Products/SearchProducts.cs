using Arcanic.Endpoints;
using Arcanic.FluentValidation;
using Arcanic.Mediator.Query.Abstractions;
using Arcanic.Mediator.Query.Abstractions.Handler;
using Arcanic.Mediator.Request.Abstractions;
using Arcanic.Result;
using Microsoft.EntityFrameworkCore;
using ModularMonolith.Catalog.Domain.Products;
using ModularMonolith.Shared.Persistence;

namespace ModularMonolith.Catalog.Features.Products;

/// <summary>
/// A page of products ordered by name, optionally filtered on part of the name. Read from the query string:
/// <c>GET /v1/products?name=key&amp;skip=0&amp;take=20</c>.
/// </summary>
internal sealed record SearchProductsQuery(string? Name, int? Skip, int? Take) : IQuery<Result<IReadOnlyList<SearchProductsResponse>>>
{
    public const int DefaultTake = 20;
}

internal sealed record SearchProductsResponse(Guid Id, string Name, string Sku, decimal Price, bool IsActive);

internal sealed class SearchProductsValidator : AbstractValidator<SearchProductsQuery>
{
    public SearchProductsValidator()
    {
        RuleFor(static query => query.Name).MaximumLength(200);
        RuleFor(static query => query.Skip).GreaterThanOrEqualTo(0);
        RuleFor(static query => query.Take).InclusiveBetween(1, 100);
    }
}

internal sealed class SearchProductsHandler(AppDbContext dbContext)
    : IQueryHandler<SearchProductsQuery, Result<IReadOnlyList<SearchProductsResponse>>>
{
    public async Task<Result<IReadOnlyList<SearchProductsResponse>>> HandleAsync(SearchProductsQuery query, CancellationToken cancellationToken = default)
    {
        var products = dbContext.Set<Product>().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Name))
        {
            var lowerName = query.Name.Trim().ToLowerInvariant();
            products = products.Where(product => product.Name.ToLower().Contains(lowerName));
        }

        var page = await products
            .OrderBy(static product => product.Name)
            .Skip(query.Skip ?? 0)
            .Take(query.Take ?? SearchProductsQuery.DefaultTake)
            .Select(static product => new SearchProductsResponse(product.Id, product.Name, product.Sku, product.Price, product.IsActive))
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<SearchProductsResponse>>(page);
    }
}

internal sealed class SearchProductsEndpoint(IMediator mediator) : IEndpoint<SearchProductsQuery, Result<IReadOnlyList<SearchProductsResponse>>>
{
    public static void Configure(IEndpointDefinition endpoint) =>
        endpoint.Get()
            .InGroup<ProductsGroup>()
            .Name("SearchProducts")
            .Summary("Search products")
            .Description("A page of products ordered by name, optionally filtered on part of the name.");

    public Task<Result<IReadOnlyList<SearchProductsResponse>>> HandleAsync(SearchProductsQuery query, CancellationToken cancellationToken) =>
        mediator.SendAsync(query, cancellationToken);
}
