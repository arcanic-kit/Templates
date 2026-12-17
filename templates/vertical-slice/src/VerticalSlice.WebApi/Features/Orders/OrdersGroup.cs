using Arcanic.Endpoints;
using VerticalSlice.WebApi.Common.Endpoints;

namespace VerticalSlice.WebApi.Features.Orders;

/// <summary>The order slices' endpoints: <c>/v1/orders</c>, tagged for OpenAPI.</summary>
public sealed class OrdersGroup : IEndpointGroup<ApiV1Group>
{
    public static void Configure(IEndpointGroupDefinition group) => group.Prefix("orders").Tags("Orders");
}
