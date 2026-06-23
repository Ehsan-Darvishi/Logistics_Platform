using FluentValidation;
using Logistics.Application.Interfaces;
using Logistics.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Logistics.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(ApplicationAssemblyMarker).Assembly);

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<ICourierService, CourierService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IDispatchService, DispatchService>();
        services.AddScoped<ITrackingService, TrackingService>();

        return services;
    }
}
