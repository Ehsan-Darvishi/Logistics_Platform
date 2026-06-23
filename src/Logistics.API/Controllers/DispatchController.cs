using Logistics.API.Extensions;
using Logistics.Application.DTOs.Orders;
using Logistics.Application.Interfaces;
using Logistics.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.API.Controllers;

/// <summary>
/// Dispatching endpoints for courier assignment.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = $"{UserRole.Admin},{UserRole.Customer}")]
[Produces("application/json")]
public class DispatchController(IDispatchService dispatchService) : ControllerBase
{
    /// <summary>
    /// Assigns the nearest available courier to an order using Haversine distance.
    /// </summary>
    /// <param name="orderId">The order to assign.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Updated order with assigned courier.</returns>
    [HttpPost("assign/{orderId:guid}")]
    [ProducesResponseType(typeof(Models.ApiResponse<OrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Models.ApiResponse<OrderResponse>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Models.ApiResponse<OrderResponse>), StatusCodes.Status409Conflict)]
    public async Task<IResult> AssignNearestCourier(
        Guid orderId,
        CancellationToken cancellationToken) =>
        (await dispatchService.AssignNearestCourierAsync(orderId, cancellationToken)).ToHttpResult();
}
