using Arcanic.Repository;
using CleanArchitecture.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Persistence.Repositories.Orders;

internal sealed class OrderRepository(AppDbContext dbContext)
    : EfCoreRepository<AppDbContext, Order, Guid>(dbContext), IOrderRepository
{
    public Task<Order?> GetWithLinesAsync(Guid id, CancellationToken cancellationToken = default) =>
        Set.Include(order => order.Lines).FirstOrDefaultAsync(order => order.Id == id, cancellationToken);
}
