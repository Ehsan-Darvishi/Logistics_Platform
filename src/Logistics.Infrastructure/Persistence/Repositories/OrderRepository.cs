using Logistics.Domain.Entities;
using Logistics.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Persistence.Repositories;

public class OrderRepository : Repository<Order>
{
    public OrderRepository(ApplicationDbContext context) : base(context)
    {
    }

    public override async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await DbSet
            .Include(o => o.StatusHistory)
            .Include(o => o.Customer)
            .Include(o => o.Courier)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public override async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await DbSet
            .AsNoTracking()
            .Include(o => o.StatusHistory)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);
}
