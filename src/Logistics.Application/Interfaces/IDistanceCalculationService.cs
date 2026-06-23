namespace Logistics.Application.Interfaces;

public interface IDistanceCalculationService
{
    double CalculateDistanceKm(double fromLatitude, double fromLongitude, double toLatitude, double toLongitude);
}
