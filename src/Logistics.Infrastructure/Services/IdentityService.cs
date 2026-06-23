using Logistics.Application.DTOs.Auth;
using Logistics.Application.Interfaces;
using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using Logistics.Domain.Interfaces;
using Logistics.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace Logistics.Infrastructure.Services;

public class IdentityService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IJwtTokenService jwtTokenService,
    IUnitOfWork unitOfWork) : IIdentityService
{
    public async Task<(bool Succeeded, string? Error)> RegisterUserAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
        {
            return (false, "Email is already registered.");
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            PhoneNumber = request.PhoneNumber,
            CreatedAt = DateTime.UtcNow
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            return (false, string.Join("; ", createResult.Errors.Select(e => e.Description)));
        }

        var roleResult = await userManager.AddToRoleAsync(user, request.Role);
        if (!roleResult.Succeeded)
        {
            return (false, string.Join("; ", roleResult.Errors.Select(e => e.Description)));
        }

        if (request.Role == UserRole.Customer)
        {
            var customer = new Customer
            {
                Id = Guid.NewGuid(),
                FullName = request.FullName,
                PhoneNumber = request.PhoneNumber,
                UserId = user.Id,
                CreatedAt = DateTime.UtcNow
            };
            await unitOfWork.Customers.AddAsync(customer, cancellationToken);
            user.CustomerId = customer.Id;
            await userManager.UpdateAsync(user);
        }
        else if (request.Role == UserRole.Courier)
        {
            var courier = new Courier
            {
                Id = Guid.NewGuid(),
                FullName = request.FullName,
                PhoneNumber = request.PhoneNumber,
                Latitude = 0,
                Longitude = 0,
                Status = CourierStatus.Offline,
                UserId = user.Id,
                CreatedAt = DateTime.UtcNow
            };
            await unitOfWork.Couriers.AddAsync(courier, cancellationToken);
            user.CourierId = courier.Id;
            await userManager.UpdateAsync(user);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Succeeded, string? Error, AuthResponse? Response)> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            return (false, "Invalid credentials.", null);
        }

        var signInResult = await signInManager.CheckPasswordSignInAsync(user, request.Password, false);
        if (!signInResult.Succeeded)
        {
            return (false, "Invalid credentials.", null);
        }

        var roles = await userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? UserRole.Customer;
        var (token, expiresAt) = jwtTokenService.GenerateToken(user, roles);

        var response = new AuthResponse(token, expiresAt, user.Email ?? string.Empty, user.FullName, role);
        return (true, null, response);
    }
}
