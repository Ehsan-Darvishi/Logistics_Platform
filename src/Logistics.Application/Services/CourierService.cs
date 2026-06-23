using Logistics.Application.Common;
using Logistics.Application.DTOs.Couriers;
using Logistics.Application.Interfaces;
using Logistics.Application.Mappings;
using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using Logistics.Domain.Interfaces;

namespace Logistics.Application.Services;

public class CourierService(IUnitOfWork unitOfWork) : ICourierService
{
    public async Task<Result<CourierResponse>> CreateAsync(
        CreateCourierRequest request,
        CancellationToken cancellationToken = default)
    {
        var courier = new Courier
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName,
            PhoneNumber = request.PhoneNumber,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Status = CourierStatus.Available,
            CreatedAt = DateTime.UtcNow
        };

        await unitOfWork.Couriers.AddAsync(courier, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(courier.ToResponse());
    }

    public async Task<Result<CourierResponse>> UpdateLocationAsync(
        Guid id,
        UpdateCourierLocationRequest request,
        CancellationToken cancellationToken = default)
    {
        var courier = await unitOfWork.Couriers.GetByIdAsync(id, cancellationToken);
        if (courier is null)
        {
            return Result.Failure<CourierResponse>("Courier not found.", "COURIER_NOT_FOUND");
        }

        courier.Latitude = request.Latitude;
        courier.Longitude = request.Longitude;
        unitOfWork.Couriers.Update(courier);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(courier.ToResponse());
    }

    public async Task<Result<CourierResponse>> UpdateStatusAsync(
        Guid id,
        UpdateCourierStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        var courier = await unitOfWork.Couriers.GetByIdAsync(id, cancellationToken);
        if (courier is null)
        {
            return Result.Failure<CourierResponse>("Courier not found.", "COURIER_NOT_FOUND");
        }

        courier.Status = request.Status;
        unitOfWork.Couriers.Update(courier);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(courier.ToResponse());
    }

    public async Task<Result<CourierResponse>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var courier = await unitOfWork.Couriers.GetByIdAsync(id, cancellationToken);
        if (courier is null)
        {
            return Result.Failure<CourierResponse>("Courier not found.", "COURIER_NOT_FOUND");
        }

        return Result.Success(courier.ToResponse());
    }

    public async Task<Result<IReadOnlyList<CourierResponse>>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var couriers = await unitOfWork.Couriers.GetAllAsync(cancellationToken);
        return Result.Success<IReadOnlyList<CourierResponse>>(
            couriers.Select(c => c.ToResponse()).ToList());
    }
}
