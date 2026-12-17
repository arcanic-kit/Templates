using Arcanic.Repository;
using CleanArchitecture.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Persistence.Repositories.Orders;

internal sealed class OrderReadRepository(AppDbContext dbContext)
    : EfCoreReadRepository<AppDbContext, Order, Guid>(dbContext), IOrderReadRepository
{
    public Task<Order?> GetWithLinesAsync(Guid id, CancellationToken cancellationToken = default) =>
        Query.Include(order => order.Lines).FirstOrDefaultAsync(order => order.Id == id, cancellationToken);
}
