using Arcanic.Mediator.Query.Abstractions;
using Arcanic.Result;

namespace CleanArchitecture.Application.UseCases.Products.GetById;

public sealed record GetProductByIdQuery(Guid Id) : IQuery<Result<ProductDto>>;
