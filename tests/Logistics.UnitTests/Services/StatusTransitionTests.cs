using FluentAssertions;
using Logistics.Application.Interfaces;
using Logistics.Application.Services;
using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using Logistics.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace Logistics.UnitTests.Services;

public class StatusTransitionTests
{
    [Fact]
    public void Order_TransitionTo_ValidPath_UpdatesStatus()
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            Status = OrderStatus.Created,
            CreatedAt = DateTime.UtcNow
        };

        order.TransitionTo(OrderStatus.Assigned, "Assigned");
        order.Status.Should().Be(OrderStatus.Assigned);
        order.StatusHistory.Should().ContainSingle(h => h.Status == OrderStatus.Assigned);
    }

    [Fact]
    public void Order_TransitionTo_InvalidPath_ThrowsException()
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            Status = OrderStatus.Created,
            CreatedAt = DateTime.UtcNow
        };

        var act = () => order.TransitionTo(OrderStatus.Delivered);
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public async Task AcceptAsync_ValidOrder_TransitionsToAccepted()
    {
        var orderId = Guid.NewGuid();
        var courierId = Guid.NewGuid();
        var order = new Order
        {
            Id = orderId,
            CustomerId = Guid.NewGuid(),
            CourierId = courierId,
            Status = OrderStatus.Assigned,
            CreatedAt = DateTime.UtcNow
        };

        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.Orders.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);
        unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var sut = new OrderService(
            unitOfWork.Object,
            Mock.Of<IDistanceCalculationService>(),
            Mock.Of<IDispatchService>(),
            Mock.Of<IOrderNotificationService>(),
            Mock.Of<ILogger<OrderService>>());

        var result = await sut.AcceptAsync(orderId, courierId);

        result.IsSuccess.Should().BeTrue();
        order.Status.Should().Be(OrderStatus.Accepted);
    }

    [Fact]
    public async Task DeliverAsync_ValidOrder_SetsCourierAvailable()
    {
        var orderId = Guid.NewGuid();
        var courierId = Guid.NewGuid();
        var order = new Order
        {
            Id = orderId,
            CustomerId = Guid.NewGuid(),
            CourierId = courierId,
            Status = OrderStatus.Accepted,
            CreatedAt = DateTime.UtcNow
        };
        order.TransitionTo(OrderStatus.PickedUp, "Picked up");

        var courier = new Courier
        {
            Id = courierId,
            FullName = "Courier",
            Status = CourierStatus.Busy,
            CreatedAt = DateTime.UtcNow
        };

        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.Orders.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);
        unitOfWork.Setup(u => u.Couriers.GetByIdAsync(courierId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(courier);
        unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var sut = new OrderService(
            unitOfWork.Object,
            Mock.Of<IDistanceCalculationService>(),
            Mock.Of<IDispatchService>(),
            Mock.Of<IOrderNotificationService>(),
            Mock.Of<ILogger<OrderService>>());

        var result = await sut.DeliverAsync(orderId, courierId);

        result.IsSuccess.Should().BeTrue();
        order.Status.Should().Be(OrderStatus.Delivered);
        courier.Status.Should().Be(CourierStatus.Available);
    }
}
