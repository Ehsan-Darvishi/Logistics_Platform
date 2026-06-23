using Logistics.Application.Interfaces;

namespace Logistics.Infrastructure.Services;

public class HaversineDistanceService : IDistanceCalculationService
{
    private const double EarthRadiusKm = 6371.0;

    public double CalculateDistanceKm(
        double fromLatitude,
        double fromLongitude,
        double toLatitude,
        double toLongitude)
    {
        var lat1 = DegreesToRadians(fromLatitude);
        var lat2 = DegreesToRadians(toLatitude);
        var deltaLat = DegreesToRadians(toLatitude - fromLatitude);
        var deltaLon = DegreesToRadians(toLongitude - fromLongitude);

        var a = Math.Sin(deltaLat / 2) * Math.Sin(deltaLat / 2) +
                Math.Cos(lat1) * Math.Cos(lat2) *
                Math.Sin(deltaLon / 2) * Math.Sin(deltaLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return Math.Round(EarthRadiusKm * c, 2);
    }

    private static double DegreesToRadians(double degrees) => degrees * Math.PI / 180.0;
}
