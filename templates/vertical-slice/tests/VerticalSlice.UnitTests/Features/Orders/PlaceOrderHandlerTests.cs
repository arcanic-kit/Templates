using Arcanic.Mediator.Event.Abstractions;
using Arcanic.Repository.Abstractions;
using VerticalSlice.UnitTests.Support;
using VerticalSlice.WebApi.Domain.Orders;
using VerticalSlice.WebApi.Domain.Products;
using VerticalSlice.WebApi.Features.Orders;

namespace VerticalSlice.UnitTests.Features.Orders;

/// <summary>Placing an order.</summary>
public sealed class PlaceOrderHandlerTests
{
    private readonly IProductRepository _productRepository = Substitute.For<IProductRepository>();
    private readonly IOrderRepository _orderRepository = Substitute.For<IOrderRepository>();
    private readonly IPublisher _publisher = Substitute.For<IPublisher>();
    private readonly IUnitOfWork _unitOfWork;
    private readonly PlaceOrderHandler _handler;

    public PlaceOrderHandlerTests()
    {
        _unitOfWork = UnitOfWorkFactory.With(_productRepository, _orderRepository);
        _handler = new PlaceOrderHandler(_unitOfWork, _publisher, Clock.At(Clock.Now));
    }

    private void GivenProducts(params Product[] products) =>
        _productRepository.GetByIdsAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>()).Returns(products);

    /// <summary>The order is staged, saved once, announced, and its id returned.</summary>
    [Fact]
    public async Task ProductsAvailable_SavesOrderAndPublishesEvent()
    {
        // Arrange
        var keyboard = Product.Create("Keyboard", "KB-001", 50m).Value;
        GivenProducts(keyboard);

        // Act
        var result = await _handler.HandleAsync(new PlaceOrderCommand("ada@example.com", [new PlaceOrderLine(keyboard.Id, 2)]), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        await _orderRepository.Received(1).AddAsync(
            Arg.Is<Order>(order => order.Id == result.Value.Id && order.Total == 100m && order.PlacedAtUtc == Clock.Now.UtcDateTime),
            Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _publisher.Received(1).PublishAsync(
            Arg.Is<OrderPlacedEvent>(placed => placed.OrderId == result.Value.Id && placed.Total == 100m),
            Arg.Any<CancellationToken>());
    }

    /// <summary>An unknown product is not found; nothing is saved or published.</summary>
    [Fact]
    public async Task ProductDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        GivenProducts();
        var unknownId = Guid.NewGuid();

        // Act
        var result = await _handler.HandleAsync(new PlaceOrderCommand("ada@example.com", [new PlaceOrderLine(unknownId, 1)]), CancellationToken.None);

        // Assert
        Assert.Equal(ProductErrors.NotFound(unknownId), result.Error);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        await _publisher.DidNotReceive().PublishAsync(Arg.Any<IEvent>(), Arg.Any<CancellationToken>());
    }

    /// <summary>An inactive product fails the order's own rule; nothing is saved or published.</summary>
    [Fact]
    public async Task ProductInactive_ReturnsProductUnavailable()
    {
        // Arrange
        var keyboard = Product.Create("Keyboard", "KB-001", 50m).Value;
        keyboard.Deactivate();
        GivenProducts(keyboard);

        // Act
        var result = await _handler.HandleAsync(new PlaceOrderCommand("ada@example.com", [new PlaceOrderLine(keyboard.Id, 1)]), CancellationToken.None);

        // Assert
        Assert.Equal(OrderErrors.ProductUnavailable(keyboard.Id), result.Error);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        await _publisher.DidNotReceive().PublishAsync(Arg.Any<IEvent>(), Arg.Any<CancellationToken>());
    }
}
