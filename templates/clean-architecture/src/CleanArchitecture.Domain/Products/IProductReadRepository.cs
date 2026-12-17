using Arcanic.Repository.Abstractions;

namespace CleanArchitecture.Domain.Products;

/// <summary>
/// The read side of the product, for queries and for a command's lookups that change nothing. What it returns is
/// untracked, so it's cheaper to read and can't be saved by accident.
/// </summary>
public interface IProductReadRepository : IReadRepository<Product, Guid>
{
    /// <summary>A page of products ordered by name, optionally only those whose name contains <paramref name="name"/>.</summary>
    Task<IReadOnlyList<Product>> SearchAsync(string? name, int skip, int take, CancellationToken cancellationToken = default);

    /// <summary>The products among <paramref name="ids"/> that exist; unknown ids are left out.</summary>
    Task<IReadOnlyList<Product>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default);
}
