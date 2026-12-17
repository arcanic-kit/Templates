using Arcanic.Result;
using CleanArchitecture.Application.UseCases.Orders.Place;
using CleanArchitecture.Domain.Orders;
using CleanArchitecture.WebApi.Endpoints.V1.Orders.Place;
using CleanArchitecture.WebApi.UnitTests.Support;
using CommandHandler = Arcanic.Mediator.Command.Abstractions.Handler.ICommandHandler<
    CleanArchitecture.Application.UseCases.Orders.Place.PlaceOrderCommand,
    Arcanic.Result.Result<System.Guid>>;

namespace CleanArchitecture.WebApi.UnitTests.Endpoints.V1.Orders.Place;

/// <summary>The place-order endpoint.</summary>
public sealed class PlaceOrderEndpointTests
{
    private static readonly Guid ProductId = Guid.NewGuid();
    private static readonly PlaceOrderRequest Request = new("ada@example.com", [new PlaceOrderLineRequest(ProductId, 2)]);

    private readonly CommandHandler _handler = Substitute.For<CommandHandler>();
    private readonly PlaceOrderEndpoint _endpoint;

    public PlaceOrderEndpointTests() => _endpoint = new PlaceOrderEndpoint(MediatorFactory.ForHandler(_handler));

    /// <summary>A placed order is answered with 200 and its id, after sending the matching command.</summary>
    [Fact]
    public async Task PlacementSucceeds_ReturnsOrderId()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        _handler.HandleAsync(Arg.Any<PlaceOrderCommand>(), Arg.Any<CancellationToken>()).Returns(orderId);

        // Act
        var result = await _endpoint.HandleAsync(Request, CancellationToken.None);

        // Assert
        Assert.Equal(StatusCodes.Status200OK, EndpointResult.StatusCodeOf(result));
        Assert.Equal(orderId, EndpointResult.BodyOf(result).Data!.Id);
        await _handler.Received(1).HandleAsync(
            Arg.Is<PlaceOrderCommand>(command =>
                command.CustomerEmail == "ada@example.com"
                && command.Lines.Single().ProductId == ProductId
                && command.Lines.Single().Quantity == 2),
            Arg.Any<CancellationToken>());
    }

    /// <summary>A failure is answered with the status of its error type: a conflict is a 409.</summary>
    [Fact]
    public async Task PlacementFails_ReturnsErrorStatus()
    {
        // Arrange
        _handler.HandleAsync(Arg.Any<PlaceOrderCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<Guid>(OrderErrors.ProductUnavailable(ProductId)));

        // Act
        var result = await _endpoint.HandleAsync(Request, CancellationToken.None);

        // Assert
        Assert.Equal(StatusCodes.Status409Conflict, EndpointResult.StatusCodeOf(result));
    }
}
