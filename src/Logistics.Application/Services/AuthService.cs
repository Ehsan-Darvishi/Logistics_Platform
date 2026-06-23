using Logistics.Application.Common;
using Logistics.Application.DTOs.Auth;
using Logistics.Application.Interfaces;

namespace Logistics.Application.Services;

public class AuthService(IIdentityService identityService) : IAuthService
{
    public async Task<Result<AuthResponse>> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        var (succeeded, error) = await identityService.RegisterUserAsync(request, cancellationToken);
        if (!succeeded)
        {
            return Result.Failure<AuthResponse>(error ?? "Registration failed.", "AUTH_REGISTER_FAILED");
        }

        var loginResult = await identityService.LoginAsync(
            new LoginRequest(request.Email, request.Password),
            cancellationToken);

        if (!loginResult.Succeeded || loginResult.Response is null)
        {
            return Result.Failure<AuthResponse>(
                loginResult.Error ?? "Registration succeeded but login failed.",
                "AUTH_LOGIN_FAILED");
        }

        return Result.Success(loginResult.Response);
    }

    public async Task<Result<AuthResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var (succeeded, error, response) = await identityService.LoginAsync(request, cancellationToken);
        if (!succeeded || response is null)
        {
            return Result.Failure<AuthResponse>(error ?? "Invalid credentials.", "AUTH_INVALID_CREDENTIALS");
        }

        return Result.Success(response);
    }
}
