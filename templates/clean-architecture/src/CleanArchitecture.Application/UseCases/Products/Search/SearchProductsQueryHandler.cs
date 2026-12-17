using Arcanic.Mediator.Query.Abstractions.Handler;
using Arcanic.Repository.Abstractions;
using Arcanic.Result;
using CleanArchitecture.Domain.Products;

namespace CleanArchitecture.Application.UseCases.Products.Search;

public sealed class SearchProductsQueryHandler(IUnitOfWork unitOfWork) : IQueryHandler<SearchProductsQuery, Result<IReadOnlyList<ProductDto>>>
{
    public async Task<Result<IReadOnlyList<ProductDto>>> HandleAsync(SearchProductsQuery query, CancellationToken cancellationToken = default)
    {
        var productReadRepository = unitOfWork.GetRepository<IProductReadRepository>();
        var products = await productReadRepository.SearchAsync(query.Name, query.Skip, query.Take, cancellationToken);

        return Result.Success<IReadOnlyList<ProductDto>>([.. products.Select(ProductDto.From)]);
    }
}
