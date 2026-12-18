using Arcanic.Endpoints;
using ModularMonolith.Shared.Endpoints;

namespace ModularMonolith.Ordering.Features.Orders;

/// <summary>The order slices' endpoints: <c>/v1/orders</c>, tagged for OpenAPI.</summary>
internal sealed class OrdersGroup : IEndpointGroup<ApiV1Group>
{
    public static void Configure(IEndpointGroupDefinition group) => group.Prefix("orders").Tags("Orders");
}
