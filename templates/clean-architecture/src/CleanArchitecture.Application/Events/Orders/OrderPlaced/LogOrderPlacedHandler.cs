using Arcanic.Mediator.Event.Abstractions.Handler;
using Microsoft.Extensions.Logging;

namespace CleanArchitecture.Application.Events.Orders.OrderPlaced;

/// <summary>Logs every placed order.</summary>
public sealed class LogOrderPlacedHandler(ILogger<LogOrderPlacedHandler> logger) : IEventHandler<OrderPlacedEvent>
{
    public Task HandleAsync(OrderPlacedEvent @event, CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "Order {OrderId} placed by {CustomerEmail} for a total of {Total}",
            @event.OrderId,
            @event.CustomerEmail,
            @event.Total);

        return Task.CompletedTask;
    }
}
