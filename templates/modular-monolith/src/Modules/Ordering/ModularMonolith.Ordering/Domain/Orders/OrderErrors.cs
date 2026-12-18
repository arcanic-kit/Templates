using Arcanic.Result;

namespace ModularMonolith.Ordering.Domain.Orders;

/// <summary>The order's expected failures.</summary>
internal static class OrderErrors
{
    public static readonly Error CustomerEmailRequired = Error.Validation("Order.CustomerEmailRequired", "An order needs the customer's email.");

    public static readonly Error NoLines = Error.Validation("Order.NoLines", "An order needs at least one line.");

    public static readonly Error DuplicateProduct = Error.Validation("Order.DuplicateProduct", "A product can appear only once in an order.");

    public static Error InvalidQuantity(Guid productId) =>
        Error.Validation("Order.InvalidQuantity", $"The quantity of product {productId} must be greater than zero.");

    public static Error ProductUnavailable(Guid productId) =>
        Error.Conflict("Order.ProductUnavailable", $"Product {productId} can no longer be ordered.");

    public static Error ProductNotFound(Guid productId) =>
        Error.NotFound("Order.ProductNotFound", $"Product {productId} was not found.");

    public static Error NotFound(Guid id) => Error.NotFound("Order.NotFound", $"Order {id} was not found.");

    public static Error AlreadyCancelled(Guid id) => Error.Conflict("Order.AlreadyCancelled", $"Order {id} is already cancelled.");
}
