namespace CleanArchitecture.WebApi.Endpoints.V1.Orders.GetById;

/// <summary>The status is sent as its name ("Placed", "Cancelled"), so the HTTP contract doesn't depend on the enum's values.</summary>
public sealed record GetOrderByIdResponse(
    Guid Id,
    string CustomerEmail,
    string Status,
    DateTime PlacedAtUtc,
    DateTime? CancelledAtUtc,
    decimal Total,
    IReadOnlyList<GetOrderByIdLineResponse> Lines);

public sealed record GetOrderByIdLineResponse(Guid ProductId, string ProductName, decimal UnitPrice, int Quantity, decimal LineTotal);
