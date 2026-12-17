using Arcanic.Mediator.Command.Abstractions;
using Arcanic.Result;

namespace CleanArchitecture.Application.UseCases.Orders.Cancel;

public sealed record CancelOrderCommand(Guid Id) : ICommand<Result>;
