using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.WebApi.Endpoints.V1.Products.ChangePrice;

/// <summary>A route value and a body in one request: <c>PUT /v1/products/{id}/price</c> with <c>{ "price": 59.90 }</c>.</summary>
public sealed record ChangeProductPriceRequest([FromRoute] Guid Id, [FromBody] ChangeProductPriceBody Body);

public sealed record ChangeProductPriceBody(decimal Price);
