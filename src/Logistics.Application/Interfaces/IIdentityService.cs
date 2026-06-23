using Logistics.Application.DTOs.Auth;

namespace Logistics.Application.Interfaces;

public interface IIdentityService
{
    Task<(bool Succeeded, string? Error)> RegisterUserAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default);

    Task<(bool Succeeded, string? Error, AuthResponse? Response)> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);
}
