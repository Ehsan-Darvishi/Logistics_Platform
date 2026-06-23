using Logistics.Domain.Enums;

namespace Logistics.Application.DTOs.Couriers;

public record CreateCourierRequest(string FullName, string PhoneNumber, double Latitude, double Longitude);

public record UpdateCourierLocationRequest(double Latitude, double Longitude);

public record UpdateCourierStatusRequest(CourierStatus Status);

public record CourierResponse(
    Guid Id,
    string FullName,
    string PhoneNumber,
    double Latitude,
    double Longitude,
    CourierStatus Status,
    DateTime CreatedAt);
