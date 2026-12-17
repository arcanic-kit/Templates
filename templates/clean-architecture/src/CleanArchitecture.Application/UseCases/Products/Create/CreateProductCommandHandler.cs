using Arcanic.Mediator.Command.Abstractions.Handler;
using Arcanic.Repository.Abstractions;
using Arcanic.Result;
using CleanArchitecture.Domain.Products;

namespace CleanArchitecture.Application.UseCases.Products.Create;

// A command handler depends on the unit of work alone and gets the repositories it needs from it, so everything
// it stages is saved together, in one transaction, by one SaveChangesAsync.
public sealed class CreateProductCommandHandler(IUnitOfWork unitOfWork) : ICommandHandler<CreateProductCommand, Result<Guid>>
{
    public async Task<Result<Guid>> HandleAsync(CreateProductCommand command, CancellationToken cancellationToken = default)
    {
        var productRepository = unitOfWork.GetRepository<IProductRepository>();

        if (await productRepository.SkuExistsAsync(Product.NormalizeSku(command.Sku), cancellationToken))
        {
            return ProductErrors.DuplicateSku(Product.NormalizeSku(command.Sku));
        }

        var product = Product.Create(command.Name, command.Sku, command.Price);

        if (product.IsFailure)
        {
            return product.Error;
        }

        // The repository only stages the insert; the unit of work saves it.
        await productRepository.AddAsync(product.Value, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return product.Value.Id;
    }
}
