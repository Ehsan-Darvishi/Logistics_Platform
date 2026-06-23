namespace Logistics.Application.Interfaces;

public interface IOrderNotificationService
{
    Task NotifyOrderAssignedAsync(Guid orderId, Guid courierId, CancellationToken cancellationToken = default);
    Task NotifyOrderAcceptedAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task NotifyOrderPickedUpAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task NotifyOrderDeliveredAsync(Guid orderId, CancellationToken cancellationToken = default);
}
