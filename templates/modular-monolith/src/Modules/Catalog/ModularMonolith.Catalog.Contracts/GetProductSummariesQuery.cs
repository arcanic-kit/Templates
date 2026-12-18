using Arcanic.Mediator.Query.Abstractions;
using Arcanic.Result;

namespace ModularMonolith.Catalog.Contracts;

/// <summary>
/// Asks the Catalog module for the products among <see cref="Ids"/>; unknown ids are left out of the answer. Another
/// module sends it through <c>IMediator</c>, so it depends on this contract, never on how Catalog stores its products.
/// </summary>
public sealed record GetProductSummariesQuery(IReadOnlyCollection<Guid> Ids) : IQuery<Result<IReadOnlyList<ProductSummary>>>;

/// <summary>What the Catalog module tells other modules about a product.</summary>
public sealed record ProductSummary(Guid Id, string Name, decimal Price, bool IsActive);
