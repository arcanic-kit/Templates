using Arcanic.Mediator.Command.Abstractions;
using Arcanic.Result;

namespace CleanArchitecture.Application.UseCases.Products.Create;

/// <summary>Adds a product to the catalog. Returns the new product's id.</summary>
public sealed record CreateProductCommand(string Name, string Sku, decimal Price) : ICommand<Result<Guid>>;
