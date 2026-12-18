using Arcanic.Mediator.Event.Abstractions;

namespace ModularMonolith.Ordering.Contracts;

/// <summary>
/// Published by the Ordering module once an order is saved, for the other modules to react to (Notifications sends the
/// confirmation email). An integration event is part of the module's public contract: it carries ids and values,
/// never entities, and changing it means changing the modules that handle it.
/// </summary>
public sealed record OrderPlacedIntegrationEvent(Guid OrderId, string CustomerEmail, decimal Total) : IEvent;
