using Arcanic.Repository.Abstractions;

namespace ModularMonolith.Ordering.Domain.Orders;

/// <summary>The order's repository, for the command slices: what it loads is tracked.</summary>
internal interface IOrderRepository : IRepository<Order, Guid>
{
    /// <summary>The whole aggregate, lines included, as a command that changes the order needs it.</summary>
    Task<Order?> GetWithLinesAsync(Guid id, CancellationToken cancellationToken = default);
}
