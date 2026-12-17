using Arcanic.Mediator.Command.Abstractions;
using Arcanic.Result;

namespace CleanArchitecture.Application.UseCases.Products.Deactivate;

/// <summary>Stops a product from being ordered. Products are never deleted, since orders point at them.</summary>
public sealed record DeactivateProductCommand(Guid Id) : ICommand<Result>;
