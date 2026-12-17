using Arcanic.FluentValidation.Testing;
using CleanArchitecture.WebApi.Endpoints.V1.Products.Create;

namespace CleanArchitecture.WebApi.UnitTests.Endpoints.V1.Products.Create;

/// <summary>The create-product request's rules.</summary>
public sealed class CreateProductRequestValidatorTests
{
    private readonly CreateProductRequestValidator _validator = new();

    /// <summary>A well-formed request passes.</summary>
    [Fact]
    public void ValidRequest_HasNoErrors()
    {
        // Act
        var result = _validator.TestValidate(new CreateProductRequest("Keyboard", "KB-001", 49.90m));

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    /// <summary>Name, SKU and a positive price are required.</summary>
    [Fact]
    public void EmptyRequest_HasAnErrorPerField()
    {
        // Act
        var result = _validator.TestValidate(new CreateProductRequest("", "", 0m));

        // Assert
        result.ShouldHaveValidationErrorFor(static request => request.Name);
        result.ShouldHaveValidationErrorFor(static request => request.Sku);
        result.ShouldHaveValidationErrorFor(static request => request.Price);
    }
}
