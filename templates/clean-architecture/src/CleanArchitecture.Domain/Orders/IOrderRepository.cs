using Arcanic.Repository.Abstractions;

namespace CleanArchitecture.Domain.Orders;

/// <summary>The write side of the order, for commands: what it loads is tracked.</summary>
public interface IOrderRepository : IRepository<Order, Guid>
{
    /// <summary>The whole aggregate, lines included, as a command that changes the order needs it.</summary>
    Task<Order?> GetWithLinesAsync(Guid id, CancellationToken cancellationToken = default);
}
