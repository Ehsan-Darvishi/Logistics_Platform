namespace Logistics.Domain.Interfaces;

public interface IUnitOfWork
{
    IRepository<Entities.Customer> Customers { get; }
    IRepository<Entities.Courier> Couriers { get; }
    IRepository<Entities.Order> Orders { get; }
    IRepository<Entities.OrderStatusHistory> OrderStatusHistories { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
