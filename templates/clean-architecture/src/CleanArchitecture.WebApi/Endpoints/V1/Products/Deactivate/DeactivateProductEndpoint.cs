using Arcanic.Endpoints;
using Arcanic.Mediator.Request.Abstractions;
using Arcanic.Result;
using CleanArchitecture.Application.UseCases.Products.Deactivate;

namespace CleanArchitecture.WebApi.Endpoints.V1.Products.Deactivate;

public sealed class DeactivateProductEndpoint(IMediator mediator) : IEndpoint<DeactivateProductRequest, Result>
{
    public static void Configure(IEndpointDefinition endpoint) =>
        endpoint.Post("{id:guid}/deactivate")
            .InGroup<ProductsGroup>()
            .Name("DeactivateProduct")
            .Summary("Deactivate a product")
            .Description("The product can no longer be ordered. Products are never deleted, since orders point at them.")
            .ProducesProblem(StatusCodes.Status404NotFound, StatusCodes.Status409Conflict);

    public Task<Result> HandleAsync(DeactivateProductRequest request, CancellationToken cancellationToken) =>
        mediator.SendAsync(new DeactivateProductCommand(request.Id), cancellationToken);
}
