using ModularMonolith.Catalog.Domain.Products;

namespace ModularMonolith.Catalog.UnitTests.Domain.Products;

/// <summary>The product's rules.</summary>
public sealed class ProductTests
{
    /// <summary>Creating a product.</summary>
    public sealed class Create
    {
        /// <summary>A valid product is active, with a trimmed name and an upper-case SKU.</summary>
        [Fact]
        public void ValidProduct_IsActiveWithNormalizedValues()
        {
            // Act
            var result = Product.Create("  Keyboard ", " kb-001 ", 49.90m);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Keyboard", result.Value.Name);
            Assert.Equal("KB-001", result.Value.Sku);
            Assert.True(result.Value.IsActive);
        }

        /// <summary>A price of zero or less is refused.</summary>
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void PriceNotPositive_ReturnsInvalidPrice(decimal price)
        {
            // Act
            var result = Product.Create("Keyboard", "KB-001", price);

            // Assert
            Assert.Equal(ProductErrors.InvalidPrice, result.Error);
        }

        /// <summary>A blank name is refused.</summary>
        [Fact]
        public void BlankName_ReturnsNameRequired()
        {
            // Act
            var result = Product.Create(" ", "KB-001", 10m);

            // Assert
            Assert.Equal(ProductErrors.NameRequired, result.Error);
        }
    }

    /// <summary>Deactivating a product.</summary>
    public sealed class Deactivate
    {
        /// <summary>An active product becomes inactive.</summary>
        [Fact]
        public void ActiveProduct_BecomesInactive()
        {
            // Arrange
            var product = Product.Create("Keyboard", "KB-001", 10m).Value;

            // Act
            var result = product.Deactivate();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.False(product.IsActive);
        }

        /// <summary>Deactivating twice is a conflict.</summary>
        [Fact]
        public void AlreadyInactive_ReturnsConflict()
        {
            // Arrange
            var product = Product.Create("Keyboard", "KB-001", 10m).Value;
            product.Deactivate();

            // Act
            var result = product.Deactivate();

            // Assert
            Assert.Equal("Product.AlreadyInactive", result.Error.Code);
        }
    }
}
