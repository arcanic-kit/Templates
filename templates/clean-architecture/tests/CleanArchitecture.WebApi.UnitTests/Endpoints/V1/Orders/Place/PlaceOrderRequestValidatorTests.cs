using Arcanic.FluentValidation.Testing;
using CleanArchitecture.WebApi.Endpoints.V1.Orders.Place;

namespace CleanArchitecture.WebApi.UnitTests.Endpoints.V1.Orders.Place;

/// <summary>The place-order request's rules.</summary>
public sealed class PlaceOrderRequestValidatorTests
{
    private readonly PlaceOrderRequestValidator _validator = new();

    private static PlaceOrderLineRequest Line(int quantity = 1) => new(Guid.NewGuid(), quantity);

    /// <summary>A well-formed request passes.</summary>
    [Fact]
    public void ValidRequest_HasNoErrors()
    {
        // Act
        var result = _validator.TestValidate(new PlaceOrderRequest("ada@example.com", [Line(), Line(3)]));

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    /// <summary>The customer's email must be an email address.</summary>
    [Fact]
    public void InvalidEmail_HasCustomerEmailError()
    {
        // Act
        var result = _validator.TestValidate(new PlaceOrderRequest("not-an-email", [Line()]));

        // Assert
        result.ShouldHaveValidationErrorFor(static request => request.CustomerEmail);
    }

    /// <summary>An order needs at least one line.</summary>
    [Fact]
    public void NoLines_HasLinesError()
    {
        // Act
        var result = _validator.TestValidate(new PlaceOrderRequest("ada@example.com", []));

        // Assert
        result.ShouldHaveValidationErrorFor(static request => request.Lines);
    }

    /// <summary>The same product twice is refused before reaching the domain.</summary>
    [Fact]
    public void SameProductTwice_HasLinesError()
    {
        // Arrange
        var line = Line();

        // Act
        var result = _validator.TestValidate(new PlaceOrderRequest("ada@example.com", [line, line with { Quantity = 2 }]));

        // Assert
        result.ShouldHaveValidationErrorFor(static request => request.Lines);
    }

    /// <summary>Each line is checked by the line validator: a quantity of zero is refused.</summary>
    [Fact]
    public void ZeroQuantity_HasLineQuantityError()
    {
        // Act
        var result = _validator.TestValidate(new PlaceOrderRequest("ada@example.com", [Line(0)]));

        // Assert
        result.ShouldHaveValidationErrorFor("Lines[0].Quantity");
    }
}
