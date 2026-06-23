using Logistics.Application.Common;
using Logistics.Application.DTOs.Orders;

namespace Logistics.Application.Interfaces;

public interface IDispatchService
{
    Task<Result<OrderResponse>> AssignNearestCourierAsync(Guid orderId, CancellationToken cancellationToken = default);
}
