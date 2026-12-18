using Arcanic.Endpoints;
using Arcanic.Mediator.Query.Abstractions;
using Arcanic.Mediator.Query.Abstractions.Handler;
using Arcanic.Mediator.Request.Abstractions;
using Arcanic.Result;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using ModularMonolith.Catalog.Domain.Products;
using ModularMonolith.Shared.Persistence;

namespace ModularMonolith.Catalog.Features.Products;

/// <summary>Read from the route: <c>GET /v1/products/{id}</c>.</summary>
internal sealed record GetProductQuery(Guid Id) : IQuery<Result<GetProductResponse>>;

internal sealed record GetProductResponse(Guid Id, string Name, string Sku, decimal Price, bool IsActive);

// A query handler reads AppDbContext directly and projects straight into its response: it changes nothing, so it
// needs no aggregate, no repository and no unit of work, and it selects only the columns it returns.
internal sealed class GetProductHandler(AppDbContext dbContext) : IQueryHandler<GetProductQuery, Result<GetProductResponse>>
{
    public async Task<Result<GetProductResponse>> HandleAsync(GetProductQuery query, CancellationToken cancellationToken = default)
    {
        var product = await dbContext.Set<Product>()
            .Where(product => product.Id == query.Id)
            .Select(static product => new GetProductResponse(product.Id, product.Name, product.Sku, product.Price, product.IsActive))
            .FirstOrDefaultAsync(cancellationToken);

        return product is null ? ProductErrors.NotFound(query.Id) : product;
    }
}

internal sealed class GetProductEndpoint(IMediator mediator) : IEndpoint<GetProductQuery, Result<GetProductResponse>>
{
    public static void Configure(IEndpointDefinition endpoint) =>
        endpoint.Get("{id:guid}")
            .InGroup<ProductsGroup>()
            .Name("GetProduct")
            .Summary("Get a product")
            .ProducesProblem(StatusCodes.Status404NotFound);

    public Task<Result<GetProductResponse>> HandleAsync(GetProductQuery query, CancellationToken cancellationToken) =>
        mediator.SendAsync(query, cancellationToken);
}
