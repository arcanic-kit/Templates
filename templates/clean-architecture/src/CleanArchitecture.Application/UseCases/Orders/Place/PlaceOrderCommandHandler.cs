using Arcanic.Mediator.Command.Abstractions.Handler;
using Arcanic.Mediator.Event.Abstractions;
using Arcanic.Repository.Abstractions;
using Arcanic.Result;
using CleanArchitecture.Application.Events.Orders.OrderPlaced;
using CleanArchitecture.Domain.Orders;
using CleanArchitecture.Domain.Products;

namespace CleanArchitecture.Application.UseCases.Orders.Place;

/// <summary>
/// A command that reads one aggregate (the products, through their read side: nothing about them changes) and
/// creates another (the order, through its write side), then publishes an event once the order is saved.
/// </summary>
public sealed class PlaceOrderCommandHandler(IUnitOfWork unitOfWork, IPublisher publisher, TimeProvider timeProvider)
    : ICommandHandler<PlaceOrderCommand, Result<Guid>>
{
    public async Task<Result<Guid>> HandleAsync(PlaceOrderCommand command, CancellationToken cancellationToken = default)
    {
        var productIds = command.Lines.Select(static line => line.ProductId).Distinct().ToArray();
        var productReadRepository = unitOfWork.GetRepository<IProductReadRepository>();
        var products = (await productReadRepository.GetByIdsAsync(productIds, cancellationToken))
            .ToDictionary(static product => product.Id);

        var items = new List<OrderItem>(command.Lines.Count);

        foreach (var line in command.Lines)
        {
            if (!products.TryGetValue(line.ProductId, out var product))
            {
                return ProductErrors.NotFound(line.ProductId);
            }

            items.Add(new OrderItem(product, line.Quantity));
        }

        // The order's own rules (at least one line, active products, positive quantities) are the domain's.
        var order = Order.Place(command.CustomerEmail, items, timeProvider.GetUtcNow().UtcDateTime);

        if (order.IsFailure)
        {
            return order.Error;
        }

        var orderRepository = unitOfWork.GetRepository<IOrderRepository>();
        await orderRepository.AddAsync(order.Value, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Published after the save, so a handler never reacts to an order that wasn't stored.
        await publisher.PublishAsync(new OrderPlacedEvent(order.Value.Id, order.Value.CustomerEmail, order.Value.Total), cancellationToken);

        return order.Value.Id;
    }
}
