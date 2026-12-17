using Arcanic.Endpoints;
using Arcanic.Mediator.Request.Abstractions;
using Arcanic.Result;
using CleanArchitecture.Application.UseCases.Orders;
using CleanArchitecture.Application.UseCases.Orders.GetById;

namespace CleanArchitecture.WebApi.Endpoints.V1.Orders.GetById;

public sealed class GetOrderByIdEndpoint(IMediator mediator) : IEndpoint<GetOrderByIdRequest, Result<GetOrderByIdResponse>>
{
    public static void Configure(IEndpointDefinition endpoint) =>
        endpoint.Get("{id:guid}")
            .InGroup<OrdersGroup>()
            .Name("GetOrderById")
            .Summary("Get an order")
            .ProducesProblem(StatusCodes.Status404NotFound);

    public async Task<Result<GetOrderByIdResponse>> HandleAsync(GetOrderByIdRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.SendAsync(new GetOrderByIdQuery(request.Id), cancellationToken);

        return result.Map(ToResponse);
    }

    private static GetOrderByIdResponse ToResponse(OrderDto order) =>
        new(
            order.Id,
            order.CustomerEmail,
            order.Status.ToString(),
            order.PlacedAtUtc,
            order.CancelledAtUtc,
            order.Total,
            [.. order.Lines.Select(static line =>
                new GetOrderByIdLineResponse(line.ProductId, line.ProductName, line.UnitPrice, line.Quantity, line.LineTotal))]);
}
