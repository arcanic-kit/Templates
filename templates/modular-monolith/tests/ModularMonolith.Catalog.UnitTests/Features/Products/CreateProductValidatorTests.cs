using Arcanic.FluentValidation.Testing;
using ModularMonolith.Catalog.Features.Products;

namespace ModularMonolith.Catalog.UnitTests.Features.Products;

/// <summary>The create-product request's rules.</summary>
public sealed class CreateProductValidatorTests
{
    private readonly CreateProductValidator _validator = new();

    /// <summary>A well-formed request passes.</summary>
    [Fact]
    public void ValidRequest_HasNoErrors()
    {
        // Act
        var result = _validator.TestValidate(new CreateProductCommand("Keyboard", "KB-001", 49.90m));

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    /// <summary>Name, SKU and a positive price are required.</summary>
    [Fact]
    public void EmptyRequest_HasAnErrorPerField()
    {
        // Act
        var result = _validator.TestValidate(new CreateProductCommand("", "", 0m));

        // Assert
        result.ShouldHaveValidationErrorFor(static command => command.Name);
        result.ShouldHaveValidationErrorFor(static command => command.Sku);
        result.ShouldHaveValidationErrorFor(static command => command.Price);
    }
}
