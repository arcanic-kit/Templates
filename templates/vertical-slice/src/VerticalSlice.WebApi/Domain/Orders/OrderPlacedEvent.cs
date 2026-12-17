using Arcanic.Mediator.Event.Abstractions;

namespace VerticalSlice.WebApi.Domain.Orders;

/// <summary>
/// A domain event: an order was placed and saved. It belongs to the order, next to its aggregate, rather than to the
/// slice that publishes it, because any slice may react to it. The place-order slice publishes it after the save;
/// each reaction is a slice of its own, started by the event instead of an HTTP request (Features/Orders/
/// SendOrderConfirmation.cs, ...), so adding one is adding a file. It carries ids and values, never entities.
/// </summary>
public sealed record OrderPlacedEvent(Guid OrderId, string CustomerEmail, decimal Total) : IEvent;
