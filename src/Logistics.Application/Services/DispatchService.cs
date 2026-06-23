using Logistics.Application.Common;
using Logistics.Application.DTOs.Orders;
using Logistics.Application.Interfaces;
using Logistics.Application.Mappings;
using Logistics.Domain.Enums;
using Logistics.Domain.Interfaces;

namespace Logistics.Application.Services;

public class DispatchService(
    IUnitOfWork unitOfWork,
    IDistanceCalculationService distanceService,
    IOrderNotificationService notificationService) : IDispatchService
{
    public async Task<Result<OrderResponse>> AssignNearestCourierAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var order = await unitOfWork.Orders.GetByIdAsync(orderId, cancellationToken);
        if (order is null)
        {
            return Result.Failure<OrderResponse>("Order not found.", "ORDER_NOT_FOUND");
        }

        if (order.Status is not (OrderStatus.Created or OrderStatus.Assigned))
        {
            return Result.Failure<OrderResponse>(
                "Order cannot be assigned in its current status.",
                "INVALID_ORDER_STATUS");
        }

        var availableCouriers = await unitOfWork.Couriers.FindAsync(
            c => c.Status == CourierStatus.Available,
            cancellationToken);

        if (availableCouriers.Count == 0)
        {
            return Result.Failure<OrderResponse>(
                "No available couriers found.",
                "NO_AVAILABLE_COURIERS");
        }

        var nearest = availableCouriers
            .Select(c => new
            {
                CourierId = c.Id,
                Distance = distanceService.CalculateDistanceKm(
                    c.Latitude,
                    c.Longitude,
                    order.PickupLatitude,
                    order.PickupLongitude)
            })
            .OrderBy(x => x.Distance)
            .First();

        var nearestCourier = await unitOfWork.Couriers.GetByIdAsync(nearest.CourierId, cancellationToken);
        if (nearestCourier is null)
        {
            return Result.Failure<OrderResponse>("Courier not found.", "COURIER_NOT_FOUND");
        }

        order.CourierId = nearestCourier.Id;

        if (order.Status == OrderStatus.Created)
        {
            order.TransitionTo(OrderStatus.Assigned, $"Assigned to courier {nearestCourier.FullName}");
        }

        nearestCourier.Status = CourierStatus.Busy;

        unitOfWork.Orders.Update(order);
        unitOfWork.Couriers.Update(nearestCourier);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await notificationService.NotifyOrderAssignedAsync(order.Id, nearestCourier.Id, cancellationToken);

        return Result.Success(order.ToResponse());
    }
}
