using Arcanic.Endpoints;
using Arcanic.Mediator.Query.Abstractions;
using Arcanic.Mediator.Query.Abstractions.Handler;
using Arcanic.Mediator.Request.Abstractions;
using Arcanic.Result;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using ModularMonolith.Ordering.Domain.Orders;
using ModularMonolith.Shared.Persistence;

namespace ModularMonolith.Ordering.Features.Orders;

/// <summary>Read from the route: <c>GET /v1/orders/{id}</c>.</summary>
internal sealed record GetOrderQuery(Guid Id) : IQuery<Result<GetOrderResponse>>;

/// <summary>The status is sent as its name ("Placed", "Cancelled"), so the HTTP contract doesn't depend on the enum's values.</summary>
internal sealed record GetOrderResponse(
    Guid Id,
    string CustomerEmail,
    string Status,
    DateTime PlacedAtUtc,
    DateTime? CancelledAtUtc,
    decimal Total,
    IReadOnlyList<GetOrderLineResponse> Lines);

internal sealed record GetOrderLineResponse(Guid ProductId, string ProductName, decimal UnitPrice, int Quantity, decimal LineTotal);

// Reads AppDbContext directly, untracked. The order is loaded whole and mapped in memory rather than projected in
// SQL, because its totals are computed by the domain (Order.Total, OrderLine.LineTotal), not stored.
internal sealed class GetOrderHandler(AppDbContext dbContext) : IQueryHandler<GetOrderQuery, Result<GetOrderResponse>>
{
    public async Task<Result<GetOrderResponse>> HandleAsync(GetOrderQuery query, CancellationToken cancellationToken = default)
    {
        var order = await dbContext.Set<Order>()
            .AsNoTracking()
            .Include(static order => order.Lines)
            .FirstOrDefaultAsync(order => order.Id == query.Id, cancellationToken);

        return order is null ? OrderErrors.NotFound(query.Id) : ToResponse(order);
    }

    private static GetOrderResponse ToResponse(Order order) =>
        new(
            order.Id,
            order.CustomerEmail,
            order.Status.ToString(),
            order.PlacedAtUtc,
            order.CancelledAtUtc,
            order.Total,
            [.. order.Lines.Select(static line =>
                new GetOrderLineResponse(line.ProductId, line.ProductName, line.UnitPrice, line.Quantity, line.LineTotal))]);
}

internal sealed class GetOrderEndpoint(IMediator mediator) : IEndpoint<GetOrderQuery, Result<GetOrderResponse>>
{
    public static void Configure(IEndpointDefinition endpoint) =>
        endpoint.Get("{id:guid}")
            .InGroup<OrdersGroup>()
            .Name("GetOrder")
            .Summary("Get an order")
            .ProducesProblem(StatusCodes.Status404NotFound);

    public Task<Result<GetOrderResponse>> HandleAsync(GetOrderQuery query, CancellationToken cancellationToken) =>
        mediator.SendAsync(query, cancellationToken);
}
