using Logistics.Application.DTOs.Couriers;
using Logistics.Application.DTOs.Customers;
using Logistics.Application.DTOs.Orders;
using Logistics.Domain.Entities;

namespace Logistics.Application.Mappings;

public static class EntityMapper
{
    public static CustomerResponse ToResponse(this Customer customer) =>
        new(customer.Id, customer.FullName, customer.PhoneNumber, customer.CreatedAt);

    public static CourierResponse ToResponse(this Courier courier) =>
        new(courier.Id, courier.FullName, courier.PhoneNumber, courier.Latitude, courier.Longitude,
            courier.Status, courier.CreatedAt);

    public static OrderResponse ToResponse(this Order order) =>
        new(order.Id, order.CustomerId, order.CourierId, order.PickupAddress, order.DeliveryAddress,
            order.PickupLatitude, order.PickupLongitude, order.DeliveryLatitude, order.DeliveryLongitude,
            order.DistanceKm, order.Price, order.Status, order.CreatedAt);
}
