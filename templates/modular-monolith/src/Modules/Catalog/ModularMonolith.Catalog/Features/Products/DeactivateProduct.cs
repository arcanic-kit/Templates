using Arcanic.Endpoints;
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
/// Stops a product from being ordered. Products are never deleted, since orders point at them.
/// Read from the route: <c>POST /v1/products/{id}/deactivate</c>. A POST request is read from the JSON body unless a
/// member says otherwise, hence <c>[FromRoute]</c>; a GET or DELETE request reads the route without it.
/// </summary>
internal sealed record DeactivateProductCommand([FromRoute] Guid Id) : ICommand<Result>;

internal sealed class DeactivateProductHandler(IUnitOfWork unitOfWork) : ICommandHandler<DeactivateProductCommand, Result>
{
    public async Task<Result> HandleAsync(DeactivateProductCommand command, CancellationToken cancellationToken = default)
    {
        var productRepository = unitOfWork.GetRepository<IProductRepository>();
        var product = await productRepository.GetByIdAsync(command.Id, cancellationToken);

        if (product is null)
        {
            return ProductErrors.NotFound(command.Id);
        }

        var deactivated = product.Deactivate();

        if (deactivated.IsFailure)
        {
            return deactivated;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

internal sealed class DeactivateProductEndpoint(IMediator mediator) : IEndpoint<DeactivateProductCommand, Result>
{
    public static void Configure(IEndpointDefinition endpoint) =>
        endpoint.Post("{id:guid}/deactivate")
            .InGroup<ProductsGroup>()
            .Name("DeactivateProduct")
            .Summary("Deactivate a product")
            .Description("The product can no longer be ordered. Products are never deleted, since orders point at them.")
            .ProducesProblem(StatusCodes.Status404NotFound, StatusCodes.Status409Conflict);

    public Task<Result> HandleAsync(DeactivateProductCommand command, CancellationToken cancellationToken) =>
        mediator.SendAsync(command, cancellationToken);
}
