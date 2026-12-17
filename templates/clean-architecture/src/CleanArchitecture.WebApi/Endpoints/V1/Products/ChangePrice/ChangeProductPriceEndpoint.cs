using Arcanic.Endpoints;
using Arcanic.Mediator.Request.Abstractions;
using Arcanic.Result;
using CleanArchitecture.Application.UseCases.Products.ChangePrice;

namespace CleanArchitecture.WebApi.Endpoints.V1.Products.ChangePrice;

/// <summary>Returns no data: a success is a 200 envelope without data.</summary>
public sealed class ChangeProductPriceEndpoint(IMediator mediator) : IEndpoint<ChangeProductPriceRequest, Result>
{
    public static void Configure(IEndpointDefinition endpoint) =>
        endpoint.Put("{id:guid}/price")
            .InGroup<ProductsGroup>()
            .Name("ChangeProductPrice")
            .Summary("Change a product's price")
            .Description("Placed orders keep the price they were placed at.")
            .ProducesProblem(StatusCodes.Status404NotFound);

    public Task<Result> HandleAsync(ChangeProductPriceRequest request, CancellationToken cancellationToken) =>
        mediator.SendAsync(new ChangeProductPriceCommand(request.Id, request.Body.Price), cancellationToken);
}
