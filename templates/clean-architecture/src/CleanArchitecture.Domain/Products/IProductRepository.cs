using Arcanic.Repository.Abstractions;

namespace CleanArchitecture.Domain.Products;

/// <summary>
/// The write side of the product, for commands. What it loads is tracked, so changes made to a product are saved
/// by <see cref="IUnitOfWork.SaveChangesAsync"/>. GetByIdAsync, AddAsync, Update and Remove come from
/// <see cref="IRepository{TAggregate, TId}"/>; only the product's own queries are declared here.
/// </summary>
public interface IProductRepository : IRepository<Product, Guid>
{
    Task<bool> SkuExistsAsync(string sku, CancellationToken cancellationToken = default);
}
