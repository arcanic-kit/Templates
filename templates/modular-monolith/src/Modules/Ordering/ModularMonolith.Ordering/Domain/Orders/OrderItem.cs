namespace ModularMonolith.Ordering.Domain.Orders;

/// <summary>What <see cref="Order.Place"/> is asked for: a product and how many of it.</summary>
internal sealed record OrderItem(OrderedProduct Product, int Quantity);

/// <summary>
/// A product as the Ordering module sees it when an order is placed: its id, name, price and whether it can be ordered.
/// The products belong to the Catalog module, so Ordering has no Product entity: it asks Catalog through its contract
/// and keeps only these values.
/// </summary>
internal sealed record OrderedProduct(Guid Id, string Name, decimal Price, bool IsActive);
