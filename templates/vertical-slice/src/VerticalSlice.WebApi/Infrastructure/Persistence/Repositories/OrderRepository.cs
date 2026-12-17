using Arcanic.Repository;
using Microsoft.EntityFrameworkCore;
using VerticalSlice.WebApi.Domain.Orders;

namespace VerticalSlice.WebApi.Infrastructure.Persistence.Repositories;

internal sealed class OrderRepository(AppDbContext dbContext)
    : EfCoreRepository<AppDbContext, Order, Guid>(dbContext), IOrderRepository
{
    public Task<Order?> GetWithLinesAsync(Guid id, CancellationToken cancellationToken = default) =>
        Set.Include(order => order.Lines).FirstOrDefaultAsync(order => order.Id == id, cancellationToken);
}
