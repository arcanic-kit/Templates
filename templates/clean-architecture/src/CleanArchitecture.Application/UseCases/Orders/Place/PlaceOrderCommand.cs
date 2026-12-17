using Arcanic.Mediator.Command.Abstractions;
using Arcanic.Result;

namespace CleanArchitecture.Application.UseCases.Orders.Place;

/// <summary>Places an order for the given products. Returns the new order's id.</summary>
public sealed record PlaceOrderCommand(string CustomerEmail, IReadOnlyList<PlaceOrderLine> Lines) : ICommand<Result<Guid>>;

public sealed record PlaceOrderLine(Guid ProductId, int Quantity);
