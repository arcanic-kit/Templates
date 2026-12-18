using Arcanic.Endpoints;
using Arcanic.FluentValidation;
using Arcanic.Mediator.Command.Abstractions;
using Arcanic.Mediator.Command.Abstractions.Handler;
using Arcanic.Mediator.Request.Abstractions;
using Arcanic.Repository.Abstractions;
using Arcanic.Result;
using Microsoft.AspNetCore.Http;
using ModularMonolith.Catalog.Domain.Products;

namespace ModularMonolith.Catalog.Features.Products;

// A slice is one use case in one file, top to bottom: what comes in, how it's checked, what it does, what goes out,
// and its HTTP endpoint. Changing the use case means changing this file, and only this file.

/// <summary>
/// Adds a product to the catalog. The command is also the HTTP request, read from the JSON body of
/// <c>POST /v1/products</c>: in a slice, there's no layer boundary to translate across.
/// </summary>
internal sealed record CreateProductCommand(string Name, string Sku, decimal Price) : ICommand<Result<CreateProductResponse>>;

internal sealed record CreateProductResponse(Guid Id);

// Checks the request's shape before the endpoint runs. The business rules stay in the domain, which checks them
// again: a validator rejects malformed input early, it doesn't replace the domain's invariants.
internal sealed class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductValidator()
    {
        RuleFor(static command => command.Name).NotEmpty().MaximumLength(200);
        RuleFor(static command => command.Sku).NotEmpty().MaximumLength(50);
        RuleFor(static command => command.Price).GreaterThan(0);
    }
}

// A command handler changes data through the aggregates, so their rules always apply. It depends on the unit of work
// alone and gets the repositories it needs from it, so everything it stages is saved by one SaveChangesAsync.
// Internal: only the mediator calls it.
internal sealed class CreateProductHandler(IUnitOfWork unitOfWork) : ICommandHandler<CreateProductCommand, Result<CreateProductResponse>>
{
    public async Task<Result<CreateProductResponse>> HandleAsync(CreateProductCommand command, CancellationToken cancellationToken = default)
    {
        var productRepository = unitOfWork.GetRepository<IProductRepository>();
        var sku = Product.NormalizeSku(command.Sku);

        if (await productRepository.SkuExistsAsync(sku, cancellationToken))
        {
            return ProductErrors.DuplicateSku(sku);
        }

        var product = Product.Create(command.Name, command.Sku, command.Price);

        if (product.IsFailure)
        {
            return product.Error;
        }

        // The repository only stages the insert; the unit of work saves it.
        await productRepository.AddAsync(product.Value, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateProductResponse(product.Value.Id);
    }
}

// The endpoint hands the request to the mediator, so the pipeline behaviors and the mediator's telemetry run around
// the handler, and the handler is tested without HTTP.
internal sealed class CreateProductEndpoint(IMediator mediator) : IEndpoint<CreateProductCommand, Result<CreateProductResponse>>
{
    public static void Configure(IEndpointDefinition endpoint) =>
        endpoint.Post()
            .InGroup<ProductsGroup>()
            .Name("CreateProduct")
            .Summary("Create a product")
            .Description("Adds an active product to the catalog. SKUs are unique.")
            .ProducesProblem(StatusCodes.Status409Conflict);

    public Task<Result<CreateProductResponse>> HandleAsync(CreateProductCommand command, CancellationToken cancellationToken) =>
        mediator.SendAsync(command, cancellationToken);
}
