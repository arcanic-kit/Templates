using Arcanic.Endpoints;
using Arcanic.FluentValidation;
using Arcanic.Mediator.Command.Abstractions;
using Arcanic.Mediator.Command.Abstractions.Handler;
using Arcanic.Mediator.Event.Abstractions;
using Arcanic.Mediator.Request.Abstractions;
using Arcanic.Repository.Abstractions;
using Arcanic.Result;
using VerticalSlice.WebApi.Domain.Orders;
using VerticalSlice.WebApi.Domain.Products;

namespace VerticalSlice.WebApi.Features.Orders;

/// <summary>Places an order for the given products. Read from the JSON body: <c>POST /v1/orders</c>.</summary>
public sealed record PlaceOrderCommand(string CustomerEmail, IReadOnlyList<PlaceOrderLine> Lines) : ICommand<Result<PlaceOrderResponse>>;

public sealed record PlaceOrderLine(Guid ProductId, int Quantity);

public sealed record PlaceOrderResponse(Guid Id);

public sealed class PlaceOrderValidator : AbstractValidator<PlaceOrderCommand>
{
    public const int MaxLines = 50;

    public PlaceOrderValidator()
    {
        RuleFor(static command => command.CustomerEmail).NotEmpty().EmailAddress().MaximumLength(320);

        RuleFor(static command => command.Lines)
            .NotEmpty()
            .Must(static lines => lines.Count <= MaxLines)
            .WithMessage($"An order can have at most {MaxLines} lines.")
            .Must(static lines => lines.DistinctBy(static line => line.ProductId).Count() == lines.Count)
            .WithMessage("A product can appear only once in an order.");

        // Each line has its own validator, applied to every element of the collection.
        RuleForEach(static command => command.Lines).SetValidator(new PlaceOrderLineValidator());
    }
}

public sealed class PlaceOrderLineValidator : AbstractValidator<PlaceOrderLine>
{
    public PlaceOrderLineValidator()
    {
        RuleFor(static line => line.ProductId).NotEmpty();
        RuleFor(static line => line.Quantity).InclusiveBetween(1, 1000);
    }
}

/// <summary>
/// Reads one aggregate (the products) and creates another (the order), then publishes <see cref="OrderPlacedEvent"/>
/// once the order is saved. The slices that react to it (<see cref="SendOrderConfirmationHandler"/>, ...) are files
/// of their own: this one doesn't know them.
/// </summary>
internal sealed class PlaceOrderHandler(IUnitOfWork unitOfWork, IPublisher publisher, TimeProvider timeProvider)
    : ICommandHandler<PlaceOrderCommand, Result<PlaceOrderResponse>>
{
    public async Task<Result<PlaceOrderResponse>> HandleAsync(PlaceOrderCommand command, CancellationToken cancellationToken = default)
    {
        var productIds = command.Lines.Select(static line => line.ProductId).Distinct().ToArray();
        var productRepository = unitOfWork.GetRepository<IProductRepository>();
        var products = (await productRepository.GetByIdsAsync(productIds, cancellationToken))
            .ToDictionary(static product => product.Id);

        var items = new List<OrderItem>(command.Lines.Count);

        foreach (var line in command.Lines)
        {
            if (!products.TryGetValue(line.ProductId, out var product))
            {
                return ProductErrors.NotFound(line.ProductId);
            }

            items.Add(new OrderItem(product, line.Quantity));
        }

        // The order's own rules (at least one line, active products, positive quantities) are the domain's.
        var order = Order.Place(command.CustomerEmail, items, timeProvider.GetUtcNow().UtcDateTime);

        if (order.IsFailure)
        {
            return order.Error;
        }

        var orderRepository = unitOfWork.GetRepository<IOrderRepository>();
        await orderRepository.AddAsync(order.Value, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Published after the save, so a handler never reacts to an order that wasn't stored.
        await publisher.PublishAsync(new OrderPlacedEvent(order.Value.Id, order.Value.CustomerEmail, order.Value.Total), cancellationToken);

        return new PlaceOrderResponse(order.Value.Id);
    }
}

public sealed class PlaceOrderEndpoint(IMediator mediator) : IEndpoint<PlaceOrderCommand, Result<PlaceOrderResponse>>
{
    public static void Configure(IEndpointDefinition endpoint) =>
        endpoint.Post()
            .InGroup<OrdersGroup>()
            .Name("PlaceOrder")
            .Summary("Place an order")
            .Description("Orders active products at their current price.")
            .ProducesProblem(StatusCodes.Status404NotFound, StatusCodes.Status409Conflict);

    public Task<Result<PlaceOrderResponse>> HandleAsync(PlaceOrderCommand command, CancellationToken cancellationToken) =>
        mediator.SendAsync(command, cancellationToken);
}
