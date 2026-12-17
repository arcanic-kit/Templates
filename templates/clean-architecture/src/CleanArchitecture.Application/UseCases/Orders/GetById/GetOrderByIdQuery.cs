using Arcanic.Mediator.Query.Abstractions;
using Arcanic.Result;

namespace CleanArchitecture.Application.UseCases.Orders.GetById;

public sealed record GetOrderByIdQuery(Guid Id) : IQuery<Result<OrderDto>>;
