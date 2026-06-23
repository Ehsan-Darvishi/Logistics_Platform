using Logistics.Application.Common;
using Logistics.Application.DTOs.Customers;
using Logistics.Application.Interfaces;
using Logistics.Application.Mappings;
using Logistics.Domain.Entities;
using Logistics.Domain.Interfaces;

namespace Logistics.Application.Services;

public class CustomerService(IUnitOfWork unitOfWork) : ICustomerService
{
    public async Task<Result<CustomerResponse>> CreateAsync(
        CreateCustomerRequest request,
        CancellationToken cancellationToken = default)
    {
        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName,
            PhoneNumber = request.PhoneNumber,
            CreatedAt = DateTime.UtcNow
        };

        await unitOfWork.Customers.AddAsync(customer, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(customer.ToResponse());
    }

    public async Task<Result<CustomerResponse>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var customer = await unitOfWork.Customers.GetByIdAsync(id, cancellationToken);
        if (customer is null)
        {
            return Result.Failure<CustomerResponse>("Customer not found.", "CUSTOMER_NOT_FOUND");
        }

        return Result.Success(customer.ToResponse());
    }

    public async Task<Result<IReadOnlyList<CustomerResponse>>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var customers = await unitOfWork.Customers.GetAllAsync(cancellationToken);
        return Result.Success<IReadOnlyList<CustomerResponse>>(
            customers.Select(c => c.ToResponse()).ToList());
    }
}
