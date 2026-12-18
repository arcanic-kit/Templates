using Arcanic.Mediator.Event.Abstractions;
using Arcanic.Mediator.Request.Abstractions;
using Arcanic.Repository.Abstractions;
using Arcanic.Result;
using ModularMonolith.Catalog.Contracts;
using ModularMonolith.Ordering.Contracts;
using ModularMonolith.Ordering.Domain.Orders;
using ModularMonolith.Ordering.Features.Orders;
using ModularMonolith.Ordering.UnitTests.Support;

namespace ModularMonolith.Ordering.UnitTests.Features.Orders;

/// <summary>Placing an order.</summary>
public sealed class PlaceOrderHandlerTests
{
    private readonly IOrderRepository _orderRepository = Substitute.For<IOrderRepository>();
    private readonly IMediator _mediator = Substitute.For<IMediator>();
    private readonly IPublisher _publisher = Substitute.For<IPublisher>();
    private readonly IUnitOfWork _unitOfWork;
    private readonly PlaceOrderHandler _handler;

    public PlaceOrderHandlerTests()
    {
        _unitOfWork = UnitOfWorkFactory.With(_orderRepository);
        _handler = new PlaceOrderHandler(_unitOfWork, _mediator, _publisher, Clock.At(Clock.Now));
    }

    // The Catalog module's answer, as its contract describes it: the test needs no Catalog code.
    private void GivenCatalogProducts(params ProductSummary[] products) =>
        _mediator.SendAsync(Arg.Any<GetProductSummariesQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success<IReadOnlyList<ProductSummary>>(products));

    /// <summary>The products are asked from Catalog; the order is staged, saved once, announced, and its id returned.</summary>
    [Fact]
    public async Task ProductsAvailable_SavesOrderAndPublishesIntegrationEvent()
    {
        // Arrange
        var keyboard = new ProductSummary(Guid.NewGuid(), "Keyboard", 50m, IsActive: true);
        GivenCatalogProducts(keyboard);

        // Act
        var result = await _handler.HandleAsync(new PlaceOrderCommand("ada@example.com", [new PlaceOrderLine(keyboard.Id, 2)]), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        await _mediator.Received(1).SendAsync(
            Arg.Is<GetProductSummariesQuery>(query => query.Ids.SequenceEqual(new[] { keyboard.Id })),
            Arg.Any<CancellationToken>());
        await _orderRepository.Received(1).AddAsync(
            Arg.Is<Order>(order => order.Id == result.Value.Id && order.Total == 100m && order.PlacedAtUtc == Clock.Now.UtcDateTime),
            Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _publisher.Received(1).PublishAsync(
            Arg.Is<OrderPlacedIntegrationEvent>(placed => placed.OrderId == result.Value.Id && placed.Total == 100m),
            Arg.Any<CancellationToken>());
    }

    /// <summary>A product Catalog doesn't know is not found; nothing is saved or published.</summary>
    [Fact]
    public async Task ProductUnknownToCatalog_ReturnsProductNotFound()
    {
        // Arrange
        GivenCatalogProducts();
        var unknownId = Guid.NewGuid();

        // Act
        var result = await _handler.HandleAsync(new PlaceOrderCommand("ada@example.com", [new PlaceOrderLine(unknownId, 1)]), CancellationToken.None);

        // Assert
        Assert.Equal(OrderErrors.ProductNotFound(unknownId), result.Error);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        await _publisher.DidNotReceive().PublishAsync(Arg.Any<IEvent>(), Arg.Any<CancellationToken>());
    }

    /// <summary>An inactive product fails the order's own rule; nothing is saved or published.</summary>
    [Fact]
    public async Task ProductInactive_ReturnsProductUnavailable()
    {
        // Arrange
        var keyboard = new ProductSummary(Guid.NewGuid(), "Keyboard", 50m, IsActive: false);
        GivenCatalogProducts(keyboard);

        // Act
        var result = await _handler.HandleAsync(new PlaceOrderCommand("ada@example.com", [new PlaceOrderLine(keyboard.Id, 1)]), CancellationToken.None);

        // Assert
        Assert.Equal(OrderErrors.ProductUnavailable(keyboard.Id), result.Error);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        await _publisher.DidNotReceive().PublishAsync(Arg.Any<IEvent>(), Arg.Any<CancellationToken>());
    }
}
