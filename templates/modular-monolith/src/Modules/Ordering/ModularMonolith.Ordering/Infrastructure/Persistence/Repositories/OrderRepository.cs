using Arcanic.Repository;
using Microsoft.EntityFrameworkCore;
using ModularMonolith.Ordering.Domain.Orders;
using ModularMonolith.Shared.Persistence;

namespace ModularMonolith.Ordering.Infrastructure.Persistence.Repositories;

internal sealed class OrderRepository(AppDbContext dbContext)
    : EfCoreRepository<AppDbContext, Order, Guid>(dbContext), IOrderRepository
{
    public Task<Order?> GetWithLinesAsync(Guid id, CancellationToken cancellationToken = default) =>
        Set.Include(order => order.Lines).FirstOrDefaultAsync(order => order.Id == id, cancellationToken);
}
