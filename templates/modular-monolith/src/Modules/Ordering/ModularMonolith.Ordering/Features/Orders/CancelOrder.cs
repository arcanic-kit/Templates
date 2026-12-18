using Arcanic.Endpoints;
using Arcanic.Mediator.Command.Abstractions;
using Arcanic.Mediator.Command.Abstractions.Handler;
using Arcanic.Mediator.Request.Abstractions;
using Arcanic.Repository.Abstractions;
using Arcanic.Result;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ModularMonolith.Ordering.Domain.Orders;

namespace ModularMonolith.Ordering.Features.Orders;

/// <summary>
/// Read from the route: <c>POST /v1/orders/{id}/cancel</c>. A POST request is read from the JSON body unless a member
/// says otherwise, hence <c>[FromRoute]</c>.
/// </summary>
internal sealed record CancelOrderCommand([FromRoute] Guid Id) : ICommand<Result>;

internal sealed class CancelOrderHandler(IUnitOfWork unitOfWork, TimeProvider timeProvider) : ICommandHandler<CancelOrderCommand, Result>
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

internal sealed class CancelOrderEndpoint(IMediator mediator) : IEndpoint<CancelOrderCommand, Result>
{
    public static void Configure(IEndpointDefinition endpoint) =>
        endpoint.Post("{id:guid}/cancel")
            .InGroup<OrdersGroup>()
            .Name("CancelOrder")
            .Summary("Cancel an order")
            .ProducesProblem(StatusCodes.Status404NotFound, StatusCodes.Status409Conflict);

    public Task<Result> HandleAsync(CancelOrderCommand command, CancellationToken cancellationToken) =>
        mediator.SendAsync(command, cancellationToken);
}
