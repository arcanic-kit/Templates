using Arcanic.Repository.Abstractions;

namespace VerticalSlice.WebApi.Domain.Products;

/// <summary>
/// The product's repository, for the command slices: what it loads is tracked, so changes made to a product are saved
/// by <see cref="IUnitOfWork.SaveChangesAsync"/>. GetByIdAsync, AddAsync, Update and Remove come from
/// <see cref="IRepository{TAggregate, TId}"/>; only the queries the commands need are declared here. Query slices
/// don't use it: they read AppDbContext directly.
/// </summary>
public interface IProductRepository : IRepository<Product, Guid>
{
    Task<bool> SkuExistsAsync(string sku, CancellationToken cancellationToken = default);

    /// <summary>The products among <paramref name="ids"/> that exist; unknown ids are left out.</summary>
    Task<IReadOnlyList<Product>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default);
}
