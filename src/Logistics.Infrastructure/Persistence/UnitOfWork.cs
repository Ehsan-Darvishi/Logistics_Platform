using Logistics.Domain.Entities;
using Logistics.Domain.Interfaces;
using Logistics.Infrastructure.Persistence.Repositories;

namespace Logistics.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Customers = new Repository<Customer>(context);
        Couriers = new Repository<Courier>(context);
        Orders = new OrderRepository(context);
        OrderStatusHistories = new Repository<OrderStatusHistory>(context);
    }

    public IRepository<Customer> Customers { get; }
    public IRepository<Courier> Couriers { get; }
    public IRepository<Order> Orders { get; }
    public IRepository<OrderStatusHistory> OrderStatusHistories { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
