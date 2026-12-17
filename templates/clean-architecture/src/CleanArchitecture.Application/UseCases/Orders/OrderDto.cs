using CleanArchitecture.Domain.Orders;

namespace CleanArchitecture.Application.UseCases.Orders;

public sealed record OrderDto(
    Guid Id,
    string CustomerEmail,
    OrderStatus Status,
    DateTime PlacedAtUtc,
    DateTime? CancelledAtUtc,
    decimal Total,
    IReadOnlyList<OrderLineDto> Lines)
{
    public static OrderDto From(Order order) =>
        new(
            order.Id,
            order.CustomerEmail,
            order.Status,
            order.PlacedAtUtc,
            order.CancelledAtUtc,
            order.Total,
            [.. order.Lines.Select(OrderLineDto.From)]);
}

public sealed record OrderLineDto(Guid ProductId, string ProductName, decimal UnitPrice, int Quantity, decimal LineTotal)
{
    public static OrderLineDto From(OrderLine line) =>
        new(line.ProductId, line.ProductName, line.UnitPrice, line.Quantity, line.LineTotal);
}
