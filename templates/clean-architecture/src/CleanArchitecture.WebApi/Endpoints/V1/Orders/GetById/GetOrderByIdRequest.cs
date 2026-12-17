namespace CleanArchitecture.WebApi.Endpoints.V1.Orders.GetById;

/// <summary>Read from the route: <c>GET /v1/orders/{id}</c>.</summary>
public sealed record GetOrderByIdRequest(Guid Id);
