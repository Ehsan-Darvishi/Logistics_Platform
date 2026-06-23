using Logistics.Domain.Enums;

namespace Logistics.Application.DTOs.Tracking;

public record OrderStatusResponse(Guid OrderId, OrderStatus Status, DateTime UpdatedAt);

public record OrderTimelineEntryResponse(
    OrderStatus Status,
    string? Notes,
    DateTime CreatedAt);

public record OrderTimelineResponse(
    Guid OrderId,
    IReadOnlyList<OrderTimelineEntryResponse> Timeline);
