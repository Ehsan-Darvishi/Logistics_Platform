using Logistics.API.Extensions;
using Logistics.Application.DTOs.Auth;
using Logistics.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.API.Controllers;

/// <summary>
/// Authentication endpoints for user registration and login.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController(
    IAuthService authService,
    IValidator<RegisterRequest> registerValidator,
    IValidator<LoginRequest> loginValidator) : ControllerBase
{
    /// <summary>
    /// Registers a new user with the specified role.
    /// </summary>
    /// <param name="request">Registration details including email, password, and role.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>JWT token and user profile on success.</returns>
    [HttpPost("register")]
    [ProducesResponseType(typeof(Models.ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Models.ApiResponse<AuthResponse>), StatusCodes.Status400BadRequest)]
    public Task<IResult> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken) =>
        ResultExtensions.ValidateAndExecuteAsync(
            request,
            registerValidator,
            () => authService.RegisterAsync(request, cancellationToken));

    /// <summary>
    /// Authenticates a user and returns a JWT token.
    /// </summary>
    /// <param name="request">Login credentials.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>JWT token and user profile on success.</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(Models.ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Models.ApiResponse<AuthResponse>), StatusCodes.Status401Unauthorized)]
    public Task<IResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken) =>
        ResultExtensions.ValidateAndExecuteAsync(
            request,
            loginValidator,
            () => authService.LoginAsync(request, cancellationToken));
}
