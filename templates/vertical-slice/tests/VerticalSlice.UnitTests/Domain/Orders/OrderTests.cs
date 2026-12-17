using VerticalSlice.WebApi.Domain.Orders;
using VerticalSlice.WebApi.Domain.Products;

namespace VerticalSlice.UnitTests.Domain.Orders;

/// <summary>The order's rules.</summary>
public sealed class OrderTests
{
    private static readonly DateTime Now = new(2026, 1, 15, 10, 0, 0, DateTimeKind.Utc);

    private static Product NewProduct(decimal price = 10m) => Product.Create("Keyboard", $"KB-{Guid.NewGuid():N}", price).Value;

    /// <summary>Placing an order.</summary>
    public sealed class Place
    {
        /// <summary>The order keeps each product's name and price, and totals its lines.</summary>
        [Fact]
        public void ValidItems_SnapshotsProductsAndTotals()
        {
            // Arrange
            var keyboard = NewProduct(50m);
            var mouse = NewProduct(20m);

            // Act
            var result = Order.Place("ada@example.com", [new OrderItem(keyboard, 1), new OrderItem(mouse, 2)], Now);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(OrderStatus.Placed, result.Value.Status);
            Assert.Equal(90m, result.Value.Total);
            Assert.Contains(result.Value.Lines, line => line.ProductId == keyboard.Id && line.UnitPrice == 50m);
        }

        /// <summary>A later price change doesn't alter a placed order.</summary>
        [Fact]
        public void ProductPriceChangesAfterwards_OrderKeepsOriginalPrice()
        {
            // Arrange
            var keyboard = NewProduct(50m);
            var order = Order.Place("ada@example.com", [new OrderItem(keyboard, 1)], Now).Value;

            // Act
            keyboard.ChangePrice(99m);

            // Assert
            Assert.Equal(50m, order.Total);
        }

        /// <summary>An order without lines is refused.</summary>
        [Fact]
        public void NoItems_ReturnsNoLines()
        {
            // Act
            var result = Order.Place("ada@example.com", [], Now);

            // Assert
            Assert.Equal(OrderErrors.NoLines, result.Error);
        }

        /// <summary>An inactive product can't be ordered.</summary>
        [Fact]
        public void InactiveProduct_ReturnsProductUnavailable()
        {
            // Arrange
            var product = NewProduct();
            product.Deactivate();

            // Act
            var result = Order.Place("ada@example.com", [new OrderItem(product, 1)], Now);

            // Assert
            Assert.Equal("Order.ProductUnavailable", result.Error.Code);
        }

        /// <summary>The same product twice is refused.</summary>
        [Fact]
        public void SameProductTwice_ReturnsDuplicateProduct()
        {
            // Arrange
            var product = NewProduct();

            // Act
            var result = Order.Place("ada@example.com", [new OrderItem(product, 1), new OrderItem(product, 2)], Now);

            // Assert
            Assert.Equal(OrderErrors.DuplicateProduct, result.Error);
        }

        /// <summary>A quantity of zero is refused.</summary>
        [Fact]
        public void ZeroQuantity_ReturnsInvalidQuantity()
        {
            // Act
            var result = Order.Place("ada@example.com", [new OrderItem(NewProduct(), 0)], Now);

            // Assert
            Assert.Equal("Order.InvalidQuantity", result.Error.Code);
        }
    }

    /// <summary>Cancelling an order.</summary>
    public sealed class Cancel
    {
        /// <summary>A placed order becomes cancelled, with the time it was.</summary>
        [Fact]
        public void PlacedOrder_BecomesCancelled()
        {
            // Arrange
            var order = Order.Place("ada@example.com", [new OrderItem(NewProduct(), 1)], Now).Value;

            // Act
            var result = order.Cancel(Now.AddHours(1));

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(OrderStatus.Cancelled, order.Status);
            Assert.Equal(Now.AddHours(1), order.CancelledAtUtc);
        }

        /// <summary>Cancelling twice is a conflict.</summary>
        [Fact]
        public void AlreadyCancelled_ReturnsConflict()
        {
            // Arrange
            var order = Order.Place("ada@example.com", [new OrderItem(NewProduct(), 1)], Now).Value;
            order.Cancel(Now);

            // Act
            var result = order.Cancel(Now);

            // Assert
            Assert.Equal("Order.AlreadyCancelled", result.Error.Code);
        }
    }
}
