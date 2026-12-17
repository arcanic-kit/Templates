using Arcanic.Mediator.Query.Abstractions;
using Arcanic.Result;

namespace CleanArchitecture.Application.UseCases.Products.Search;

/// <summary>A page of products ordered by name, optionally filtered on part of the name.</summary>
public sealed record SearchProductsQuery(string? Name, int Skip, int Take) : IQuery<Result<IReadOnlyList<ProductDto>>>;
