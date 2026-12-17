using Arcanic.Endpoints;
using Arcanic.Mediator.Request.Abstractions;
using Arcanic.Result;
using CleanArchitecture.Application.UseCases.Products.Search;

namespace CleanArchitecture.WebApi.Endpoints.V1.Products.Search;

public sealed class SearchProductsEndpoint(IMediator mediator) : IEndpoint<SearchProductsRequest, Result<IReadOnlyList<SearchProductsResponse>>>
{
    public const int DefaultTake = 20;

    public static void Configure(IEndpointDefinition endpoint) =>
        endpoint.Get()
            .InGroup<ProductsGroup>()
            .Name("SearchProducts")
            .Summary("Search products")
            .Description("A page of products ordered by name, optionally filtered on part of the name.");

    public async Task<Result<IReadOnlyList<SearchProductsResponse>>> HandleAsync(SearchProductsRequest request, CancellationToken cancellationToken)
    {
        var query = new SearchProductsQuery(request.Name, request.Skip ?? 0, request.Take ?? DefaultTake);
        var result = await mediator.SendAsync(query, cancellationToken);

        return result.Map(static products => (IReadOnlyList<SearchProductsResponse>)
            [.. products.Select(static product => new SearchProductsResponse(product.Id, product.Name, product.Sku, product.Price, product.IsActive))]);
    }
}
