using Arcanic.Endpoints;
using ModularMonolith.Shared.Endpoints;

namespace ModularMonolith.Catalog.Features.Products;

/// <summary>The product slices' endpoints: <c>/v1/products</c>, tagged for OpenAPI.</summary>
internal sealed class ProductsGroup : IEndpointGroup<ApiV1Group>
{
    public static void Configure(IEndpointGroupDefinition group) => group.Prefix("products").Tags("Products");
}
