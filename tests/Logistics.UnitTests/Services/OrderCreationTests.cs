using FluentAssertions;
using Logistics.Application.Common;
using Logistics.Application.DTOs.Orders;
using Logistics.Application.Interfaces;
using Logistics.Application.Services;
using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using Logistics.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace Logistics.UnitTests.Services;

public class OrderCreationTests
{
    [Fact]
    public async Task CreateAsync_ValidRequest_CreatesOrderWithCreatedStatus()
    {
        var customerId = Guid.NewGuid();
        var unitOfWork = new Mock<IUnitOfWork>();
        var distanceService = new Mock<IDistanceCalculationService>();
        var dispatchService = new Mock<IDispatchService>();
        var notificationService = new Mock<IOrderNotificationService>();
        var logger = new Mock<ILogger<OrderService>>();

        var customer = new Customer
        {
            Id = customerId,
            FullName = "Test Customer",
            PhoneNumber = "1234567890",
            CreatedAt = DateTime.UtcNow
        };

        unitOfWork.Setup(u => u.Customers.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);
        distanceService.Setup(d => d.CalculateDistanceKm(It.IsAny<double>(), It.IsAny<double>(), It.IsAny<double>(), It.IsAny<double>()))
            .Returns(10.5);

        Order? capturedOrder = null;
        unitOfWork.Setup(u => u.Orders.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Callback<Order, CancellationToken>((order, _) => capturedOrder = order)
            .ReturnsAsync((Order order, CancellationToken _) => order);
        unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        dispatchService.Setup(d => d.AssignNearestCourierAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<OrderResponse>("No couriers", "NO_AVAILABLE_COURIERS"));

        var sut = new OrderService(
            unitOfWork.Object,
            distanceService.Object,
            dispatchService.Object,
            notificationService.Object,
            logger.Object);

        var request = new CreateOrderRequest(
            customerId,
            "Pickup St",
            "Delivery St",
            35.7, 51.4, 35.8, 51.5);

        var result = await sut.CreateAsync(request);

        result.IsSuccess.Should().BeTrue();
        Assert.NotNull(capturedOrder);
        capturedOrder.Status.Should().Be(OrderStatus.Created);
        capturedOrder.DistanceKm.Should().Be(10.5);
        capturedOrder.Price.Should().BeGreaterThan(0);
        capturedOrder.StatusHistory.Should().ContainSingle(h => h.Status == OrderStatus.Created);
    }

    [Fact]
    public async Task CreateAsync_CustomerNotFound_ReturnsFailure()
    {
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.Customers.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        var sut = new OrderService(
            unitOfWork.Object,
            Mock.Of<IDistanceCalculationService>(),
            Mock.Of<IDispatchService>(),
            Mock.Of<IOrderNotificationService>(),
            Mock.Of<ILogger<OrderService>>());

        var result = await sut.CreateAsync(new CreateOrderRequest(
            Guid.NewGuid(), "A", "B", 1, 1, 2, 2));

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("CUSTOMER_NOT_FOUND");
    }
}
