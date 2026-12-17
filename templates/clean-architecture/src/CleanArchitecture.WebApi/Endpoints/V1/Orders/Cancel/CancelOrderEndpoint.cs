using Arcanic.Endpoints;
using Arcanic.Mediator.Request.Abstractions;
using Arcanic.Result;
using CleanArchitecture.Application.UseCases.Orders.Cancel;

namespace CleanArchitecture.WebApi.Endpoints.V1.Orders.Cancel;

public sealed class CancelOrderEndpoint(IMediator mediator) : IEndpoint<CancelOrderRequest, Result>
{
    public static void Configure(IEndpointDefinition endpoint) =>
        endpoint.Post("{id:guid}/cancel")
            .InGroup<OrdersGroup>()
            .Name("CancelOrder")
            .Summary("Cancel an order")
            .ProducesProblem(StatusCodes.Status404NotFound, StatusCodes.Status409Conflict);

    public Task<Result> HandleAsync(CancelOrderRequest request, CancellationToken cancellationToken) =>
        mediator.SendAsync(new CancelOrderCommand(request.Id), cancellationToken);
}
