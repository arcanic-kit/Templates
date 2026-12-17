using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.WebApi.Endpoints.V1.Orders.Cancel;

/// <summary>
/// Read from the route: <c>POST /v1/orders/{id}/cancel</c>. A POST request is read from the JSON body unless a
/// member says otherwise, hence <c>[FromRoute]</c>; a GET or DELETE request reads the route without it.
/// </summary>
public sealed record CancelOrderRequest([FromRoute] Guid Id);
