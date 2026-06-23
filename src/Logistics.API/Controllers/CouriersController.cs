using Logistics.API.Extensions;
using Logistics.Application.DTOs.Couriers;
using Logistics.Application.Interfaces;
using FluentValidation;
using Logistics.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.API.Controllers;

/// <summary>
/// Courier management endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class CouriersController(
    ICourierService courierService,
    IValidator<CreateCourierRequest> createValidator,
    IValidator<UpdateCourierLocationRequest> locationValidator,
    IValidator<UpdateCourierStatusRequest> statusValidator) : ControllerBase
{
    /// <summary>
    /// Creates a new courier profile.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = UserRole.Admin)]
    [ProducesResponseType(typeof(Models.ApiResponse<CourierResponse>), StatusCodes.Status200OK)]
    public Task<IResult> Create(
        [FromBody] CreateCourierRequest request,
        CancellationToken cancellationToken) =>
        ResultExtensions.ValidateAndExecuteAsync(
            request,
            createValidator,
            () => courierService.CreateAsync(request, cancellationToken));

    /// <summary>
    /// Updates a courier's GPS location.
    /// </summary>
    [HttpPut("{id:guid}/location")]
    [Authorize(Roles = $"{UserRole.Admin},{UserRole.Courier}")]
    [ProducesResponseType(typeof(Models.ApiResponse<CourierResponse>), StatusCodes.Status200OK)]
    public Task<IResult> UpdateLocation(
        Guid id,
        [FromBody] UpdateCourierLocationRequest request,
        CancellationToken cancellationToken) =>
        ResultExtensions.ValidateAndExecuteAsync(
            request,
            locationValidator,
            () => courierService.UpdateLocationAsync(id, request, cancellationToken));

    /// <summary>
    /// Changes a courier's availability status.
    /// </summary>
    [HttpPut("{id:guid}/status")]
    [Authorize(Roles = $"{UserRole.Admin},{UserRole.Courier}")]
    [ProducesResponseType(typeof(Models.ApiResponse<CourierResponse>), StatusCodes.Status200OK)]
    public Task<IResult> UpdateStatus(
        Guid id,
        [FromBody] UpdateCourierStatusRequest request,
        CancellationToken cancellationToken) =>
        ResultExtensions.ValidateAndExecuteAsync(
            request,
            statusValidator,
            () => courierService.UpdateStatusAsync(id, request, cancellationToken));

    /// <summary>
    /// Gets a courier by unique identifier.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Models.ApiResponse<CourierResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Models.ApiResponse<CourierResponse>), StatusCodes.Status404NotFound)]
    public async Task<IResult> GetById(Guid id, CancellationToken cancellationToken) =>
        (await courierService.GetByIdAsync(id, cancellationToken)).ToHttpResult();

    /// <summary>
    /// Gets all couriers.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = UserRole.Admin)]
    [ProducesResponseType(typeof(Models.ApiResponse<IReadOnlyList<CourierResponse>>), StatusCodes.Status200OK)]
    public async Task<IResult> GetAll(CancellationToken cancellationToken) =>
        (await courierService.GetAllAsync(cancellationToken)).ToHttpResult();
}
