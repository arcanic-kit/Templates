using Arcanic.Endpoints;

namespace ModularMonolith.Shared.Endpoints;

/// <summary>
/// Version 1 of the API: every endpoint under <c>/v1</c>, whichever module it belongs to. Each module nests its own
/// group in this one (<c>ProductsGroup</c> in Catalog, <c>OrdersGroup</c> in Ordering).
/// </summary>
public sealed class ApiV1Group : IEndpointGroup
{
    public static void Configure(IEndpointGroupDefinition group) => group.Prefix("v1");
}
