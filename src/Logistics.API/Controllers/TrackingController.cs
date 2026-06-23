using Logistics.API.Extensions;
using Logistics.Application.DTOs.Tracking;
using Logistics.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.API.Controllers;

/// <summary>
/// Real-time order tracking endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class TrackingController(ITrackingService trackingService) : ControllerBase
{
    /// <summary>
    /// Gets the current status of an order.
    /// </summary>
    [HttpGet("{orderId:guid}/status")]
    [ProducesResponseType(typeof(Models.ApiResponse<OrderStatusResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Models.ApiResponse<OrderStatusResponse>), StatusCodes.Status404NotFound)]
    public async Task<IResult> GetCurrentStatus(Guid orderId, CancellationToken cancellationToken) =>
        (await trackingService.GetCurrentStatusAsync(orderId, cancellationToken)).ToHttpResult();

    /// <summary>
    /// Gets the full status timeline for an order.
    /// </summary>
    [HttpGet("{orderId:guid}/timeline")]
    [ProducesResponseType(typeof(Models.ApiResponse<OrderTimelineResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Models.ApiResponse<OrderTimelineResponse>), StatusCodes.Status404NotFound)]
    public async Task<IResult> GetTimeline(Guid orderId, CancellationToken cancellationToken) =>
        (await trackingService.GetOrderTimelineAsync(orderId, cancellationToken)).ToHttpResult();
}
