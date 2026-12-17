using Arcanic.Mediator.Command.Abstractions.Handler;
using Arcanic.Repository.Abstractions;
using Arcanic.Result;
using CleanArchitecture.Domain.Orders;

namespace CleanArchitecture.Application.UseCases.Orders.Cancel;

public sealed class CancelOrderCommandHandler(IUnitOfWork unitOfWork, TimeProvider timeProvider) : ICommandHandler<CancelOrderCommand, Result>
{
    public async Task<Result> HandleAsync(CancelOrderCommand command, CancellationToken cancellationToken = default)
    {
        var orderRepository = unitOfWork.GetRepository<IOrderRepository>();
        var order = await orderRepository.GetWithLinesAsync(command.Id, cancellationToken);

        if (order is null)
        {
            return OrderErrors.NotFound(command.Id);
        }

        var cancelled = order.Cancel(timeProvider.GetUtcNow().UtcDateTime);

        if (cancelled.IsFailure)
        {
            return cancelled;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
