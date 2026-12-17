using Arcanic.Mediator.Event.Abstractions;

namespace CleanArchitecture.Application.Events.Orders.OrderPlaced;

/// <summary>
/// Published once an order is saved. Each reaction to it is a handler of its own in this folder (log it, send the
/// confirmation email, ...), so adding one is adding a file: the command handler that publishes the event doesn't
/// know its handlers. It lives in the Application layer, so the Domain stays free of the mediator.
/// </summary>
public sealed record OrderPlacedEvent(Guid OrderId, string CustomerEmail, decimal Total) : IEvent;
