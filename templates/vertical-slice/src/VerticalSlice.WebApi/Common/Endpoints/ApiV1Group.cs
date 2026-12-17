using Arcanic.Endpoints;

namespace VerticalSlice.WebApi.Common.Endpoints;

/// <summary>
/// Version 1 of the API: every endpoint under <c>/v1</c>. Each feature folder has its own group nested in this one
/// (<c>Features/Products/ProductsGroup.cs</c>, ...).
/// </summary>
public sealed class ApiV1Group : IEndpointGroup
{
    public static void Configure(IEndpointGroupDefinition group) => group.Prefix("v1");
}
