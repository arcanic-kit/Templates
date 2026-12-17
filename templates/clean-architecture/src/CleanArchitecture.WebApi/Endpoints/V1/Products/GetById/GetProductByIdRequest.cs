namespace CleanArchitecture.WebApi.Endpoints.V1.Products.GetById;

/// <summary>Read from the route: <c>GET /v1/products/{id}</c>.</summary>
public sealed record GetProductByIdRequest(Guid Id);
