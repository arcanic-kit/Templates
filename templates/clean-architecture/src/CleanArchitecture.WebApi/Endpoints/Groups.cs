using Arcanic.Endpoints;

namespace CleanArchitecture.WebApi.Endpoints;

/// <summary>Version 1 of the API: every endpoint under <c>/v1</c>. A version 2 would be a sibling group and folder.</summary>
public sealed class ApiV1Group : IEndpointGroup
{
    public static void Configure(IEndpointGroupDefinition group) => group.Prefix("v1");
}

/// <summary>The product endpoints: <c>/v1/products</c>, tagged for OpenAPI.</summary>
public sealed class ProductsGroup : IEndpointGroup<ApiV1Group>
{
    public static void Configure(IEndpointGroupDefinition group) => group.Prefix("products").Tags("Products");
}

/// <summary>The order endpoints: <c>/v1/orders</c>, tagged for OpenAPI.</summary>
public sealed class OrdersGroup : IEndpointGroup<ApiV1Group>
{
    public static void Configure(IEndpointGroupDefinition group) => group.Prefix("orders").Tags("Orders");
}
