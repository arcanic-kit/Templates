using Arcanic.Endpoints;
using Arcanic.Mediator.Request.Abstractions;
using Arcanic.Result;
using CleanArchitecture.Application.UseCases.Orders.Place;

namespace CleanArchitecture.WebApi.Endpoints.V1.Orders.Place;

public sealed class PlaceOrderEndpoint(IMediator mediator) : IEndpoint<PlaceOrderRequest, Result<PlaceOrderResponse>>
{
    public static void Configure(IEndpointDefinition endpoint) =>
        endpoint.Post()
            .InGroup<OrdersGroup>()
            .Name("PlaceOrder")
            .Summary("Place an order")
            .Description("Orders active products at their current price.")
            .ProducesProblem(StatusCodes.Status404NotFound, StatusCodes.Status409Conflict);

    public async Task<Result<PlaceOrderResponse>> HandleAsync(PlaceOrderRequest request, CancellationToken cancellationToken)
    {
        var command = new PlaceOrderCommand(
            request.CustomerEmail,
            [.. request.Lines.Select(static line => new PlaceOrderLine(line.ProductId, line.Quantity))]);

        var result = await mediator.SendAsync(command, cancellationToken);

        return result.Map(static id => new PlaceOrderResponse(id));
    }
}
