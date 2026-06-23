using Logistics.Application.Common;
using Logistics.Application.DTOs.Tracking;
using Logistics.Application.Interfaces;
using Logistics.Domain.Interfaces;

namespace Logistics.Application.Services;

public class TrackingService(IUnitOfWork unitOfWork) : ITrackingService
{
    public async Task<Result<OrderStatusResponse>> GetCurrentStatusAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var order = await unitOfWork.Orders.GetByIdAsync(orderId, cancellationToken);
        if (order is null)
        {
            return Result.Failure<OrderStatusResponse>("Order not found.", "ORDER_NOT_FOUND");
        }

        var latestHistory = order.StatusHistory
            .OrderByDescending(h => h.CreatedAt)
            .FirstOrDefault();

        return Result.Success(new OrderStatusResponse(
            order.Id,
            order.Status,
            latestHistory?.CreatedAt ?? order.CreatedAt));
    }

    public async Task<Result<OrderTimelineResponse>> GetOrderTimelineAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var order = await unitOfWork.Orders.GetByIdAsync(orderId, cancellationToken);
        if (order is null)
        {
            return Result.Failure<OrderTimelineResponse>("Order not found.", "ORDER_NOT_FOUND");
        }

        var timeline = order.StatusHistory
            .OrderBy(h => h.CreatedAt)
            .Select(h => new OrderTimelineEntryResponse(h.Status, h.Notes, h.CreatedAt))
            .ToList();

        return Result.Success(new OrderTimelineResponse(order.Id, timeline));
    }
}
