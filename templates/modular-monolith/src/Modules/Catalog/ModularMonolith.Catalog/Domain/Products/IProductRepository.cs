using Arcanic.Repository.Abstractions;

namespace ModularMonolith.Catalog.Domain.Products;

/// <summary>
/// The product's repository, for the command slices: what it loads is tracked, so changes made to a product are saved
/// by <see cref="IUnitOfWork.SaveChangesAsync"/>. GetByIdAsync, AddAsync, Update and Remove come from
/// <see cref="IRepository{TAggregate, TId}"/>; only the queries the commands need are declared here. Query slices
/// don't use it: they read AppDbContext directly.
/// </summary>
internal interface IProductRepository : IRepository<Product, Guid>
{
    Task<bool> SkuExistsAsync(string sku, CancellationToken cancellationToken = default);
}
