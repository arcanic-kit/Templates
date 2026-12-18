using Arcanic.Repository.Abstractions;
using Arcanic.Result;

namespace ModularMonolith.Ordering.Domain.Orders;

/// <summary>
/// A customer's order: an aggregate root holding its <see cref="OrderLine"/>s. The lines change only through the
/// order and are saved with it; they have no repository of their own.
/// </summary>
internal sealed class Order : AggregateRoot<Guid>
{
    private readonly List<OrderLine> _lines = [];

    // For EF Core.
    private Order()
    {
    }

    private Order(Guid id, string customerEmail, DateTime placedAtUtc) : base(id)
    {
        CustomerEmail = customerEmail;
        PlacedAtUtc = placedAtUtc;
        Status = OrderStatus.Placed;
    }

    public string CustomerEmail { get; private set; } = string.Empty;

    public OrderStatus Status { get; private set; }

    public DateTime PlacedAtUtc { get; private set; }

    public DateTime? CancelledAtUtc { get; private set; }

    public IReadOnlyCollection<OrderLine> Lines => _lines;

    public decimal Total => _lines.Sum(static line => line.LineTotal);

    /// <summary>
    /// Places an order for the given products. The order keeps each product's id, name and current price, not the
    /// product itself: aggregates point at each other by id, and a later price change doesn't alter a placed order.
    /// </summary>
    public static Result<Order> Place(string customerEmail, IReadOnlyCollection<OrderItem> items, DateTime placedAtUtc)
    {
        if (string.IsNullOrWhiteSpace(customerEmail))
        {
            return OrderErrors.CustomerEmailRequired;
        }

        if (items.Count == 0)
        {
            return OrderErrors.NoLines;
        }

        if (items.DistinctBy(static item => item.Product.Id).Count() != items.Count)
        {
            return OrderErrors.DuplicateProduct;
        }

        var order = new Order(Guid.NewGuid(), customerEmail.Trim(), placedAtUtc);

        foreach (var item in items)
        {
            if (!item.Product.IsActive)
            {
                return OrderErrors.ProductUnavailable(item.Product.Id);
            }

            if (item.Quantity <= 0)
            {
                return OrderErrors.InvalidQuantity(item.Product.Id);
            }

            order._lines.Add(OrderLine.Create(item.Product, item.Quantity));
        }

        return order;
    }

    public Result Cancel(DateTime cancelledAtUtc)
    {
        if (Status == OrderStatus.Cancelled)
        {
            return OrderErrors.AlreadyCancelled(Id);
        }

        Status = OrderStatus.Cancelled;
        CancelledAtUtc = cancelledAtUtc;
        return Result.Success();
    }
}
