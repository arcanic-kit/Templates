using Arcanic.Mediator.Query.Abstractions.Handler;
using Arcanic.Repository.Abstractions;
using Arcanic.Result;
using CleanArchitecture.Domain.Orders;

namespace CleanArchitecture.Application.UseCases.Orders.GetById;

public sealed class GetOrderByIdQueryHandler(IUnitOfWork unitOfWork) : IQueryHandler<GetOrderByIdQuery, Result<OrderDto>>
{
    public async Task<Result<OrderDto>> HandleAsync(GetOrderByIdQuery query, CancellationToken cancellationToken = default)
    {
        var orderReadRepository = unitOfWork.GetRepository<IOrderReadRepository>();
        var order = await orderReadRepository.GetWithLinesAsync(query.Id, cancellationToken);

        return order is null ? OrderErrors.NotFound(query.Id) : OrderDto.From(order);
    }
}
