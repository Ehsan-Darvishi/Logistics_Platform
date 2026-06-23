using FluentAssertions;
using Logistics.Application.DTOs.Orders;
using Logistics.Application.Interfaces;
using Logistics.Application.Services;
using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using Logistics.Domain.Interfaces;
using Moq;

namespace Logistics.UnitTests.Services;

public class CourierAssignmentTests
{
    [Fact]
    public async Task AssignNearestCourierAsync_SelectsClosestAvailableCourier()
    {
        var orderId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var farCourierId = Guid.NewGuid();
        var nearCourierId = Guid.NewGuid();

        var order = new Order
        {
            Id = orderId,
            CustomerId = customerId,
            PickupLatitude = 35.7,
            PickupLongitude = 51.4,
            Status = OrderStatus.Created,
            CreatedAt = DateTime.UtcNow
        };

        var couriers = new List<Courier>
        {
            new()
            {
                Id = farCourierId,
                FullName = "Far Courier",
                Latitude = 36.0,
                Longitude = 52.0,
                Status = CourierStatus.Available,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = nearCourierId,
                FullName = "Near Courier",
                Latitude = 35.71,
                Longitude = 51.41,
                Status = CourierStatus.Available,
                CreatedAt = DateTime.UtcNow
            }
        };

        var unitOfWork = new Mock<IUnitOfWork>();
        var distanceService = new Mock<IDistanceCalculationService>();
        var notificationService = new Mock<IOrderNotificationService>();

        unitOfWork.Setup(u => u.Orders.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);
        unitOfWork.Setup(u => u.Couriers.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Courier, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(couriers);
        unitOfWork.Setup(u => u.Couriers.GetByIdAsync(nearCourierId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(couriers[1]);
        unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        distanceService.Setup(d => d.CalculateDistanceKm(36.0, 52.0, 35.7, 51.4)).Returns(50);
        distanceService.Setup(d => d.CalculateDistanceKm(35.71, 51.41, 35.7, 51.4)).Returns(2);

        var sut = new DispatchService(unitOfWork.Object, distanceService.Object, notificationService.Object);

        var result = await sut.AssignNearestCourierAsync(orderId);

        result.IsSuccess.Should().BeTrue();
        result.Value!.CourierId.Should().Be(nearCourierId);
        result.Value.Status.Should().Be(OrderStatus.Assigned);
        couriers[1].Status.Should().Be(CourierStatus.Busy);
        notificationService.Verify(
            n => n.NotifyOrderAssignedAsync(orderId, nearCourierId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task AssignNearestCourierAsync_NoAvailableCouriers_ReturnsFailure()
    {
        var orderId = Guid.NewGuid();
        var order = new Order
        {
            Id = orderId,
            CustomerId = Guid.NewGuid(),
            Status = OrderStatus.Created,
            CreatedAt = DateTime.UtcNow
        };

        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.Orders.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);
        unitOfWork.Setup(u => u.Couriers.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Courier, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Courier>());

        var sut = new DispatchService(
            unitOfWork.Object,
            Mock.Of<IDistanceCalculationService>(),
            Mock.Of<IOrderNotificationService>());

        var result = await sut.AssignNearestCourierAsync(orderId);

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("NO_AVAILABLE_COURIERS");
    }
}
