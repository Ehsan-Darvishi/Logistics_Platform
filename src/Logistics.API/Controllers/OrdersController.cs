using Logistics.API.Extensions;
using Logistics.Application.DTOs.Orders;
using Logistics.Application.Interfaces;
using FluentValidation;
using Logistics.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.API.Controllers;

/// <summary>
/// Order lifecycle management endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class OrdersController(
    IOrderService orderService,
    IValidator<CreateOrderRequest> createValidator) : ControllerBase
{
    /// <summary>
    /// Creates a new delivery order and triggers automatic courier dispatch.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = $"{UserRole.Admin},{UserRole.Customer}")]
    [ProducesResponseType(typeof(Models.ApiResponse<OrderResponse>), StatusCodes.Status200OK)]
    public Task<IResult> Create(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken) =>
        ResultExtensions.ValidateAndExecuteAsync(
            request,
            createValidator,
            () => orderService.CreateAsync(request, cancellationToken));

    /// <summary>
    /// Gets an order by unique identifier.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Models.ApiResponse<OrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Models.ApiResponse<OrderResponse>), StatusCodes.Status404NotFound)]
    public async Task<IResult> GetById(Guid id, CancellationToken cancellationToken) =>
        (await orderService.GetByIdAsync(id, cancellationToken)).ToHttpResult();

    /// <summary>
    /// Gets all orders.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = UserRole.Admin)]
    [ProducesResponseType(typeof(Models.ApiResponse<IReadOnlyList<OrderResponse>>), StatusCodes.Status200OK)]
    public async Task<IResult> GetAll(CancellationToken cancellationToken) =>
        (await orderService.GetAllAsync(cancellationToken)).ToHttpResult();

    /// <summary>
    /// Cancels an order that has not yet been picked up.
    /// </summary>
    [HttpPost("{id:guid}/cancel")]
    [Authorize(Roles = $"{UserRole.Admin},{UserRole.Customer}")]
    [ProducesResponseType(typeof(Models.ApiResponse<OrderResponse>), StatusCodes.Status200OK)]
    public async Task<IResult> Cancel(Guid id, CancellationToken cancellationToken) =>
        (await orderService.CancelAsync(id, cancellationToken)).ToHttpResult();

    /// <summary>
    /// Courier accepts an assigned order.
    /// </summary>
    [HttpPost("{orderId:guid}/accept")]
    [Authorize(Roles = $"{UserRole.Admin},{UserRole.Courier}")]
    [ProducesResponseType(typeof(Models.ApiResponse<OrderResponse>), StatusCodes.Status200OK)]
    public async Task<IResult> Accept(
        Guid orderId,
        [FromQuery] Guid courierId,
        CancellationToken cancellationToken) =>
        (await orderService.AcceptAsync(orderId, courierId, cancellationToken)).ToHttpResult();

    /// <summary>
    /// Courier marks the package as picked up.
    /// </summary>
    [HttpPost("{orderId:guid}/pickup")]
    [Authorize(Roles = $"{UserRole.Admin},{UserRole.Courier}")]
    [ProducesResponseType(typeof(Models.ApiResponse<OrderResponse>), StatusCodes.Status200OK)]
    public async Task<IResult> PickUp(
        Guid orderId,
        [FromQuery] Guid courierId,
        CancellationToken cancellationToken) =>
        (await orderService.PickUpAsync(orderId, courierId, cancellationToken)).ToHttpResult();

    /// <summary>
    /// Courier marks the package as delivered.
    /// </summary>
    [HttpPost("{orderId:guid}/deliver")]
    [Authorize(Roles = $"{UserRole.Admin},{UserRole.Courier}")]
    [ProducesResponseType(typeof(Models.ApiResponse<OrderResponse>), StatusCodes.Status200OK)]
    public async Task<IResult> Deliver(
        Guid orderId,
        [FromQuery] Guid courierId,
        CancellationToken cancellationToken) =>
        (await orderService.DeliverAsync(orderId, courierId, cancellationToken)).ToHttpResult();
}
