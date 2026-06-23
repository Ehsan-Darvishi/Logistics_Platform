using Logistics.Application.Common;
using Logistics.Application.DTOs.Couriers;

namespace Logistics.Application.Interfaces;

public interface ICourierService
{
    Task<Result<CourierResponse>> CreateAsync(CreateCourierRequest request, CancellationToken cancellationToken = default);
    Task<Result<CourierResponse>> UpdateLocationAsync(Guid id, UpdateCourierLocationRequest request, CancellationToken cancellationToken = default);
    Task<Result<CourierResponse>> UpdateStatusAsync(Guid id, UpdateCourierStatusRequest request, CancellationToken cancellationToken = default);
    Task<Result<CourierResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<CourierResponse>>> GetAllAsync(CancellationToken cancellationToken = default);
}
