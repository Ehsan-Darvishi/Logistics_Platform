using Logistics.Application.Common;
using Logistics.Application.DTOs.Orders;
using Logistics.Application.Interfaces;
using Logistics.Application.Mappings;
using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using Logistics.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Logistics.Application.Services;

public class OrderService(
    IUnitOfWork unitOfWork,
    IDistanceCalculationService distanceService,
    IDispatchService dispatchService,
    IOrderNotificationService notificationService,
    ILogger<OrderService> logger) : IOrderService
{
    private const decimal BaseFare = 5.00m;
    private const decimal PricePerKm = 2.50m;

    public async Task<Result<OrderResponse>> CreateAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        var customer = await unitOfWork.Customers.GetByIdAsync(request.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result.Failure<OrderResponse>("Customer not found.", "CUSTOMER_NOT_FOUND");
        }

        var distanceKm = distanceService.CalculateDistanceKm(
            request.PickupLatitude,
            request.PickupLongitude,
            request.DeliveryLatitude,
            request.DeliveryLongitude);

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = request.CustomerId,
            PickupAddress = request.PickupAddress,
            DeliveryAddress = request.DeliveryAddress,
            PickupLatitude = request.PickupLatitude,
            PickupLongitude = request.PickupLongitude,
            DeliveryLatitude = request.DeliveryLatitude,
            DeliveryLongitude = request.DeliveryLongitude,
            DistanceKm = distanceKm,
            Price = CalculatePrice(distanceKm),
            Status = OrderStatus.Created,
            CreatedAt = DateTime.UtcNow
        };

        order.StatusHistory.Add(new OrderStatusHistory
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            Status = OrderStatus.Created,
            Notes = "Order created",
            CreatedAt = DateTime.UtcNow
        });

        await unitOfWork.Orders.AddAsync(order, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var dispatchResult = await dispatchService.AssignNearestCourierAsync(order.Id, cancellationToken);
        if (dispatchResult.IsFailure)
        {
            logger.LogWarning(
                "Order {OrderId} created but auto-dispatch failed: {Error}",
                order.Id,
                dispatchResult.Error);
            return Result.Success(order.ToResponse());
        }

        return Result.Success(dispatchResult.Value!);
    }

    public async Task<Result<OrderResponse>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var order = await unitOfWork.Orders.GetByIdAsync(id, cancellationToken);
        if (order is null)
        {
            return Result.Failure<OrderResponse>("Order not found.", "ORDER_NOT_FOUND");
        }

        return Result.Success(order.ToResponse());
    }

    public async Task<Result<IReadOnlyList<OrderResponse>>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var orders = await unitOfWork.Orders.GetAllAsync(cancellationToken);
        return Result.Success<IReadOnlyList<OrderResponse>>(
            orders.Select(o => o.ToResponse()).ToList());
    }

    public async Task<Result<OrderResponse>> CancelAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var order = await unitOfWork.Orders.GetByIdAsync(id, cancellationToken);
        if (order is null)
        {
            return Result.Failure<OrderResponse>("Order not found.", "ORDER_NOT_FOUND");
        }

        try
        {
            order.TransitionTo(OrderStatus.Cancelled, "Order cancelled by customer");
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure<OrderResponse>(ex.Message, "INVALID_STATUS_TRANSITION");
        }

        if (order.CourierId.HasValue)
        {
            var courier = await unitOfWork.Couriers.GetByIdAsync(order.CourierId.Value, cancellationToken);
            if (courier is not null)
            {
                courier.Status = CourierStatus.Available;
                unitOfWork.Couriers.Update(courier);
            }
        }

        unitOfWork.Orders.Update(order);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(order.ToResponse());
    }

    public async Task<Result<OrderResponse>> AcceptAsync(
        Guid orderId,
        Guid courierId,
        CancellationToken cancellationToken = default)
    {
        return await TransitionOrderAsync(
            orderId,
            courierId,
            OrderStatus.Accepted,
            "Order accepted by courier",
            () => notificationService.NotifyOrderAcceptedAsync(orderId, cancellationToken),
            cancellationToken);
    }

    public async Task<Result<OrderResponse>> PickUpAsync(
        Guid orderId,
        Guid courierId,
        CancellationToken cancellationToken = default)
    {
        return await TransitionOrderAsync(
            orderId,
            courierId,
            OrderStatus.PickedUp,
            "Package picked up",
            () => notificationService.NotifyOrderPickedUpAsync(orderId, cancellationToken),
            cancellationToken);
    }

    public async Task<Result<OrderResponse>> DeliverAsync(
        Guid orderId,
        Guid courierId,
        CancellationToken cancellationToken = default)
    {
        var result = await TransitionOrderAsync(
            orderId,
            courierId,
            OrderStatus.Delivered,
            "Package delivered",
            () => notificationService.NotifyOrderDeliveredAsync(orderId, cancellationToken),
            cancellationToken);

        if (result.IsSuccess)
        {
            var courier = await unitOfWork.Couriers.GetByIdAsync(courierId, cancellationToken);
            if (courier is not null)
            {
                courier.Status = CourierStatus.Available;
                unitOfWork.Couriers.Update(courier);
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }

        return result;
    }

    private async Task<Result<OrderResponse>> TransitionOrderAsync(
        Guid orderId,
        Guid courierId,
        OrderStatus targetStatus,
        string notes,
        Func<Task> notify,
        CancellationToken cancellationToken)
    {
        var order = await unitOfWork.Orders.GetByIdAsync(orderId, cancellationToken);
        if (order is null)
        {
            return Result.Failure<OrderResponse>("Order not found.", "ORDER_NOT_FOUND");
        }

        if (order.CourierId != courierId)
        {
            return Result.Failure<OrderResponse>(
                "Courier is not assigned to this order.",
                "COURIER_NOT_ASSIGNED");
        }

        try
        {
            order.TransitionTo(targetStatus, notes);
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure<OrderResponse>(ex.Message, "INVALID_STATUS_TRANSITION");
        }

        unitOfWork.Orders.Update(order);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await notify();

        return Result.Success(order.ToResponse());
    }

    private static decimal CalculatePrice(double distanceKm) =>
        BaseFare + (decimal)distanceKm * PricePerKm;
}
