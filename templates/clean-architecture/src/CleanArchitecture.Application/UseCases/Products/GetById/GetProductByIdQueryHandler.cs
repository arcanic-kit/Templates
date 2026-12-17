using Arcanic.Mediator.Query.Abstractions.Handler;
using Arcanic.Repository.Abstractions;
using Arcanic.Result;
using CleanArchitecture.Domain.Products;

namespace CleanArchitecture.Application.UseCases.Products.GetById;

// A query reads through the read repository: nothing it loads is tracked, and it never saves.
public sealed class GetProductByIdQueryHandler(IUnitOfWork unitOfWork) : IQueryHandler<GetProductByIdQuery, Result<ProductDto>>
{
    public async Task<Result<ProductDto>> HandleAsync(GetProductByIdQuery query, CancellationToken cancellationToken = default)
    {
        var productReadRepository = unitOfWork.GetRepository<IProductReadRepository>();
        var product = await productReadRepository.GetByIdAsync(query.Id, cancellationToken);

        return product is null ? ProductErrors.NotFound(query.Id) : ProductDto.From(product);
    }
}
