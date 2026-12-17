using Arcanic.Mediator.Command.Abstractions;
using Arcanic.Result;

namespace CleanArchitecture.Application.UseCases.Products.ChangePrice;

public sealed record ChangeProductPriceCommand(Guid Id, decimal Price) : ICommand<Result>;
