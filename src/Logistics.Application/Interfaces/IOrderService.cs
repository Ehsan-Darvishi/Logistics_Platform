using Logistics.Application.Common;
using Logistics.Application.DTOs.Orders;

namespace Logistics.Application.Interfaces;

public interface IOrderService
{
    Task<Result<OrderResponse>> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);
    Task<Result<OrderResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<OrderResponse>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<OrderResponse>> CancelAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<OrderResponse>> AcceptAsync(Guid orderId, Guid courierId, CancellationToken cancellationToken = default);
    Task<Result<OrderResponse>> PickUpAsync(Guid orderId, Guid courierId, CancellationToken cancellationToken = default);
    Task<Result<OrderResponse>> DeliverAsync(Guid orderId, Guid courierId, CancellationToken cancellationToken = default);
}
