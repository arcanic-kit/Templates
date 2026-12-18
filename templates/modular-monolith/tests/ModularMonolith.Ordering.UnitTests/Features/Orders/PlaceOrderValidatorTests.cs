using Arcanic.FluentValidation.Testing;
using ModularMonolith.Ordering.Features.Orders;

namespace ModularMonolith.Ordering.UnitTests.Features.Orders;

/// <summary>The place-order request's rules.</summary>
public sealed class PlaceOrderValidatorTests
{
    private readonly PlaceOrderValidator _validator = new();

    private static PlaceOrderLine Line(int quantity = 1) => new(Guid.NewGuid(), quantity);

    /// <summary>A well-formed request passes.</summary>
    [Fact]
    public void ValidRequest_HasNoErrors()
    {
        // Act
        var result = _validator.TestValidate(new PlaceOrderCommand("ada@example.com", [Line(), Line(3)]));

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    /// <summary>The customer's email must be an email address.</summary>
    [Fact]
    public void InvalidEmail_HasCustomerEmailError()
    {
        // Act
        var result = _validator.TestValidate(new PlaceOrderCommand("not-an-email", [Line()]));

        // Assert
        result.ShouldHaveValidationErrorFor(static command => command.CustomerEmail);
    }

    /// <summary>An order needs at least one line.</summary>
    [Fact]
    public void NoLines_HasLinesError()
    {
        // Act
        var result = _validator.TestValidate(new PlaceOrderCommand("ada@example.com", []));

        // Assert
        result.ShouldHaveValidationErrorFor(static command => command.Lines);
    }

    /// <summary>The same product twice is refused before reaching the domain.</summary>
    [Fact]
    public void SameProductTwice_HasLinesError()
    {
        // Arrange
        var line = Line();

        // Act
        var result = _validator.TestValidate(new PlaceOrderCommand("ada@example.com", [line, line with { Quantity = 2 }]));

        // Assert
        result.ShouldHaveValidationErrorFor(static command => command.Lines);
    }

    /// <summary>Each line is checked by the line validator: a quantity of zero is refused.</summary>
    [Fact]
    public void ZeroQuantity_HasLineQuantityError()
    {
        // Act
        var result = _validator.TestValidate(new PlaceOrderCommand("ada@example.com", [Line(0)]));

        // Assert
        result.ShouldHaveValidationErrorFor("Lines[0].Quantity");
    }
}
