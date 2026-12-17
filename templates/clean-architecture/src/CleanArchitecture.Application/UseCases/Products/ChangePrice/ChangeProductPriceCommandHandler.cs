using Arcanic.Mediator.Command.Abstractions.Handler;
using Arcanic.Repository.Abstractions;
using Arcanic.Result;
using CleanArchitecture.Domain.Products;

namespace CleanArchitecture.Application.UseCases.Products.ChangePrice;

public sealed class ChangeProductPriceCommandHandler(IUnitOfWork unitOfWork) : ICommandHandler<ChangeProductPriceCommand, Result>
{
    public async Task<Result> HandleAsync(ChangeProductPriceCommand command, CancellationToken cancellationToken = default)
    {
        // Loaded through the write side, so the change below is tracked and saved.
        var productRepository = unitOfWork.GetRepository<IProductRepository>();
        var product = await productRepository.GetByIdAsync(command.Id, cancellationToken);

        if (product is null)
        {
            return ProductErrors.NotFound(command.Id);
        }

        var changed = product.ChangePrice(command.Price);

        if (changed.IsFailure)
        {
            return changed;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
