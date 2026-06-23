using FluentAssertions;
using Logistics.Infrastructure.Services;

namespace Logistics.UnitTests.Services;

public class HaversineDistanceServiceTests
{
    private readonly HaversineDistanceService _sut = new();

    [Fact]
    public void CalculateDistanceKm_SamePoint_ReturnsZero()
    {
        var distance = _sut.CalculateDistanceKm(35.6892, 51.3890, 35.6892, 51.3890);
        distance.Should().Be(0);
    }

    [Fact]
    public void CalculateDistanceKm_KnownCities_ReturnsExpectedDistance()
    {
        // Tehran to Isfahan approx 338 km
        var distance = _sut.CalculateDistanceKm(35.6892, 51.3890, 32.6539, 51.6660);
        distance.Should().BeInRange(330, 350);
    }

    [Theory]
    [InlineData(0, 0, 0, 1)]
    [InlineData(10, 20, -10, 40)]
    public void CalculateDistanceKm_AlwaysReturnsNonNegative(
        double lat1, double lon1, double lat2, double lon2)
    {
        var distance = _sut.CalculateDistanceKm(lat1, lon1, lat2, lon2);
        distance.Should().BeGreaterThanOrEqualTo(0);
    }
}
