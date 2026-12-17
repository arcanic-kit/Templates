using Arcanic.Repository.Abstractions;

namespace CleanArchitecture.Domain.Orders;

/// <summary>The read side of the order, for queries: what it returns is untracked.</summary>
public interface IOrderReadRepository : IReadRepository<Order, Guid>
{
    Task<Order?> GetWithLinesAsync(Guid id, CancellationToken cancellationToken = default);
}
