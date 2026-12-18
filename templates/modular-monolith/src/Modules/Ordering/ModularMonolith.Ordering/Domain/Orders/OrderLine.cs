using Arcanic.Repository.Abstractions;

namespace ModularMonolith.Ordering.Domain.Orders;

/// <summary>A line of an <see cref="Order"/>: an entity with an identity, but no repository of its own.</summary>
internal sealed class OrderLine : Entity<Guid>
{
    // For EF Core.
    private OrderLine()
    {
    }

    private OrderLine(Guid id, Guid productId, string productName, decimal unitPrice, int quantity) : base(id)
    {
        ProductId = productId;
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    /// <summary>The product, by id: the product itself belongs to the Catalog module.</summary>
    public Guid ProductId { get; private set; }

    /// <summary>The product's name when the order was placed.</summary>
    public string ProductName { get; private set; } = string.Empty;

    /// <summary>The product's price when the order was placed.</summary>
    public decimal UnitPrice { get; private set; }

    public int Quantity { get; private set; }

    public decimal LineTotal => UnitPrice * Quantity;

    // Internal: only the order creates its lines (Order.Place).
    internal static OrderLine Create(OrderedProduct product, int quantity) =>
        new(Guid.NewGuid(), product.Id, product.Name, product.Price, quantity);
}
