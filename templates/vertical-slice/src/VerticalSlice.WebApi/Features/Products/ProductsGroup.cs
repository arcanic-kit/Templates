using Arcanic.Endpoints;
using VerticalSlice.WebApi.Common.Endpoints;

namespace VerticalSlice.WebApi.Features.Products;

/// <summary>The product slices' endpoints: <c>/v1/products</c>, tagged for OpenAPI.</summary>
public sealed class ProductsGroup : IEndpointGroup<ApiV1Group>
{
    public static void Configure(IEndpointGroupDefinition group) => group.Prefix("products").Tags("Products");
}
