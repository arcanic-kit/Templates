using System.Globalization;
using Arcanic.Mediator.Event.Abstractions.Handler;
using Microsoft.Extensions.Logging;
using ModularMonolith.Notifications.Email;
using ModularMonolith.Ordering.Contracts;

namespace ModularMonolith.Notifications.Features.Orders;

/// <summary>When the Ordering module has placed an order, emails the customer a confirmation.</summary>
/// <remarks>
/// The event's handlers run one after another, after the order is saved. An exception here would skip the handlers
/// after this one and fail the request although the order exists, so a failed email is logged instead: the order
/// stands without it. A reaction that must never be lost would go through an outbox instead.
/// </remarks>
internal sealed class SendOrderConfirmationHandler(IEmailSender emailSender, ILogger<SendOrderConfirmationHandler> logger)
    : IEventHandler<OrderPlacedIntegrationEvent>
{
    public async Task HandleAsync(OrderPlacedIntegrationEvent @event, CancellationToken cancellationToken = default)
    {
        var email = new EmailMessage(
            @event.CustomerEmail,
            $"Your order {@event.OrderId}",
            string.Create(CultureInfo.InvariantCulture, $"Thank you for your order. Its total is {@event.Total:0.00}."));

        try
        {
            await emailSender.SendAsync(email, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "The confirmation email of order {OrderId} could not be sent", @event.OrderId);
        }
    }
}
