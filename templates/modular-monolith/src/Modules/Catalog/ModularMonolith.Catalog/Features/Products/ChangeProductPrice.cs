using Arcanic.Endpoints;
using Arcanic.FluentValidation;
using Arcanic.Mediator.Command.Abstractions;
using Arcanic.Mediator.Command.Abstractions.Handler;
using Arcanic.Mediator.Request.Abstractions;
using Arcanic.Repository.Abstractions;
using Arcanic.Result;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ModularMonolith.Catalog.Domain.Products;

namespace ModularMonolith.Catalog.Features.Products;

/// <summary>
/// A route value and a body in one request: <c>PUT /v1/products/{id}/price</c> with <c>{ "price": 59.90 }</c>.
/// Placed orders keep the price they were placed at.
/// </summary>
internal sealed record ChangeProductPriceCommand([FromRoute] Guid Id, [FromBody] ChangeProductPriceBody Body) : ICommand<Result>;

internal sealed record ChangeProductPriceBody(decimal Price);

internal sealed class ChangeProductPriceValidator : AbstractValidator<ChangeProductPriceCommand>
{
    public ChangeProductPriceValidator()
    {
        RuleFor(static command => command.Body.Price).GreaterThan(0);
    }
}

internal sealed class ChangeProductPriceHandler(IUnitOfWork unitOfWork) : ICommandHandler<ChangeProductPriceCommand, Result>
{
    public async Task<Result> HandleAsync(ChangeProductPriceCommand command, CancellationToken cancellationToken = default)
    {
        // Loaded through the repository, so the change below is tracked and saved.
        var productRepository = unitOfWork.GetRepository<IProductRepository>();
        var product = await productRepository.GetByIdAsync(command.Id, cancellationToken);

        if (product is null)
        {
            return ProductErrors.NotFound(command.Id);
        }

        var changed = product.ChangePrice(command.Body.Price);

        if (changed.IsFailure)
        {
            return changed;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

/// <summary>Returns no data: a success is a 200 envelope without data.</summary>
internal sealed class ChangeProductPriceEndpoint(IMediator mediator) : IEndpoint<ChangeProductPriceCommand, Result>
{
    public static void Configure(IEndpointDefinition endpoint) =>
        endpoint.Put("{id:guid}/price")
            .InGroup<ProductsGroup>()
            .Name("ChangeProductPrice")
            .Summary("Change a product's price")
            .Description("Placed orders keep the price they were placed at.")
            .ProducesProblem(StatusCodes.Status404NotFound);

    public Task<Result> HandleAsync(ChangeProductPriceCommand command, CancellationToken cancellationToken) =>
        mediator.SendAsync(command, cancellationToken);
}
