namespace CleanArchitecture.WebApi.Endpoints.V1.Orders.Place;

/// <summary>Read from the JSON body: <c>POST /v1/orders</c>.</summary>
public sealed record PlaceOrderRequest(string CustomerEmail, IReadOnlyList<PlaceOrderLineRequest> Lines);

public sealed record PlaceOrderLineRequest(Guid ProductId, int Quantity);
