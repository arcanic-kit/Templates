using Arcanic.Repository.Abstractions;
using CleanArchitecture.Application.UnitTests.Support;
using CleanArchitecture.Application.UseCases.Orders.Cancel;
using CleanArchitecture.Domain.Orders;
using CleanArchitecture.Domain.Products;

namespace CleanArchitecture.Application.UnitTests.UseCases.Orders.Cancel;

/// <summary>Cancelling an order.</summary>
public sealed class CancelOrderCommandHandlerTests
{
    private readonly IOrderRepository _orderRepository = Substitute.For<IOrderRepository>();
    private readonly IUnitOfWork _unitOfWork;
    private readonly CancelOrderCommandHandler _handler;

    public CancelOrderCommandHandlerTests()
    {
        _unitOfWork = UnitOfWorkFactory.With(_orderRepository);
        _handler = new CancelOrderCommandHandler(_unitOfWork, Clock.At(Clock.Now));
    }

    // Built through the domain's own factories, as production code builds it.
    private static Order PlacedOrder() =>
        Order.Place("ada@example.com", [new OrderItem(Product.Create("Keyboard", "KB-001", 50m).Value, 1)], Clock.Now.UtcDateTime).Value;

    /// <summary>A placed order is cancelled and saved once.</summary>
    [Fact]
    public async Task PlacedOrder_IsCancelledAndSaved()
    {
        // Arrange
        var order = PlacedOrder();
        _orderRepository.GetWithLinesAsync(order.Id, Arg.Any<CancellationToken>()).Returns(order);

        // Act
        var result = await _handler.HandleAsync(new CancelOrderCommand(order.Id), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    /// <summary>An unknown order is not found, and nothing is saved.</summary>
    [Fact]
    public async Task OrderDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var id = Guid.NewGuid();
        _orderRepository.GetWithLinesAsync(id, Arg.Any<CancellationToken>()).Returns((Order?)null);

        // Act
        var result = await _handler.HandleAsync(new CancelOrderCommand(id), CancellationToken.None);

        // Assert
        Assert.Equal(OrderErrors.NotFound(id), result.Error);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    /// <summary>An order already cancelled is a conflict, and nothing is saved.</summary>
    [Fact]
    public async Task OrderAlreadyCancelled_ReturnsConflict()
    {
        // Arrange
        var order = PlacedOrder();
        order.Cancel(Clock.Now.UtcDateTime);
        _orderRepository.GetWithLinesAsync(order.Id, Arg.Any<CancellationToken>()).Returns(order);

        // Act
        var result = await _handler.HandleAsync(new CancelOrderCommand(order.Id), CancellationToken.None);

        // Assert
        Assert.Equal(OrderErrors.AlreadyCancelled(order.Id), result.Error);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
