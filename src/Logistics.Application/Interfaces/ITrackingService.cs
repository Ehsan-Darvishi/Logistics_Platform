using Logistics.Application.Common;
using Logistics.Application.DTOs.Tracking;

namespace Logistics.Application.Interfaces;

public interface ITrackingService
{
    Task<Result<OrderStatusResponse>> GetCurrentStatusAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task<Result<OrderTimelineResponse>> GetOrderTimelineAsync(Guid orderId, CancellationToken cancellationToken = default);
}
