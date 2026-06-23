using Logistics.Domain.Enums;

namespace Logistics.Application.DTOs.Orders;

public record CreateOrderRequest(
    Guid CustomerId,
    string PickupAddress,
    string DeliveryAddress,
    double PickupLatitude,
    double PickupLongitude,
    double DeliveryLatitude,
    double DeliveryLongitude);

public record OrderResponse(
    Guid Id,
    Guid CustomerId,
    Guid? CourierId,
    string PickupAddress,
    string DeliveryAddress,
    double PickupLatitude,
    double PickupLongitude,
    double DeliveryLatitude,
    double DeliveryLongitude,
    double DistanceKm,
    decimal Price,
    OrderStatus Status,
    DateTime CreatedAt);
