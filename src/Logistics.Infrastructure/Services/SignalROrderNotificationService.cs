using Logistics.Application.Interfaces;
using Logistics.Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace Logistics.Infrastructure.Services;

public class SignalROrderNotificationService(IHubContext<OrderHub> hubContext) : IOrderNotificationService
{
    public Task NotifyOrderAssignedAsync(Guid orderId, Guid courierId, CancellationToken cancellationToken = default) =>
        hubContext.Clients.Group($"order-{orderId}")
            .SendAsync("OrderAssigned", new { orderId, courierId }, cancellationToken);

    public Task NotifyOrderAcceptedAsync(Guid orderId, CancellationToken cancellationToken = default) =>
        hubContext.Clients.Group($"order-{orderId}")
            .SendAsync("OrderAccepted", new { orderId }, cancellationToken);

    public Task NotifyOrderPickedUpAsync(Guid orderId, CancellationToken cancellationToken = default) =>
        hubContext.Clients.Group($"order-{orderId}")
            .SendAsync("OrderPickedUp", new { orderId }, cancellationToken);

    public Task NotifyOrderDeliveredAsync(Guid orderId, CancellationToken cancellationToken = default) =>
        hubContext.Clients.Group($"order-{orderId}")
            .SendAsync("OrderDelivered", new { orderId }, cancellationToken);
}
