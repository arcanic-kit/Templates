using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.WebApi.Endpoints.V1.Products.Deactivate;

/// <summary>
/// Read from the route: <c>POST /v1/products/{id}/deactivate</c>. A POST request is read from the JSON body unless a
/// member says otherwise, hence <c>[FromRoute]</c>.
/// </summary>
public sealed record DeactivateProductRequest([FromRoute] Guid Id);
