using Arcanic.Mediator.Command.Abstractions.Handler;
using Arcanic.Repository.Abstractions;
using Arcanic.Result;
using CleanArchitecture.Domain.Products;

namespace CleanArchitecture.Application.UseCases.Products.Deactivate;

public sealed class DeactivateProductCommandHandler(IUnitOfWork unitOfWork) : ICommandHandler<DeactivateProductCommand, Result>
{
    public async Task<Result> HandleAsync(DeactivateProductCommand command, CancellationToken cancellationToken = default)
    {
        var product = await unitOfWork.GetRepository<IProductRepository>().GetByIdAsync(command.Id, cancellationToken);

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
