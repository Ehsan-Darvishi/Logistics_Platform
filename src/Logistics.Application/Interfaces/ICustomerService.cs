using Logistics.Application.Common;
using Logistics.Application.DTOs.Customers;

namespace Logistics.Application.Interfaces;

public interface ICustomerService
{
    Task<Result<CustomerResponse>> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default);
    Task<Result<CustomerResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<CustomerResponse>>> GetAllAsync(CancellationToken cancellationToken = default);
}
