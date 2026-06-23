using Logistics.Domain.Common;
using Logistics.Domain.Enums;

namespace Logistics.Domain.Entities;

public class Order : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Guid? CourierId { get; set; }
    public string PickupAddress { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;
    public double PickupLatitude { get; set; }
    public double PickupLongitude { get; set; }
    public double DeliveryLatitude { get; set; }
    public double DeliveryLongitude { get; set; }
    public double DistanceKm { get; set; }
    public decimal Price { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Created;

    public Customer Customer { get; set; } = null!;
    public Courier? Courier { get; set; }
    public ICollection<OrderStatusHistory> StatusHistory { get; set; } = new List<OrderStatusHistory>();

    public void TransitionTo(OrderStatus newStatus, string? notes = null)
    {
        if (!CanTransitionTo(newStatus))
        {
            throw new InvalidOperationException(
                $"Cannot transition order from {Status} to {newStatus}.");
        }

        Status = newStatus;
        StatusHistory.Add(new OrderStatusHistory
        {
            Id = Guid.NewGuid(),
            OrderId = Id,
            Status = newStatus,
            Notes = notes,
            CreatedAt = DateTime.UtcNow
        });
    }

    private bool CanTransitionTo(OrderStatus newStatus)
    {
        return (Status, newStatus) switch
        {
            (OrderStatus.Created, OrderStatus.Assigned) => true,
            (OrderStatus.Created, OrderStatus.Cancelled) => true,
            (OrderStatus.Assigned, OrderStatus.Accepted) => true,
            (OrderStatus.Assigned, OrderStatus.Cancelled) => true,
            (OrderStatus.Accepted, OrderStatus.PickedUp) => true,
            (OrderStatus.Accepted, OrderStatus.Cancelled) => true,
            (OrderStatus.PickedUp, OrderStatus.Delivered) => true,
            _ => false
        };
    }
}
