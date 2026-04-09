using NearbyPlaces.Models;

namespace NearbyPlaces.Services;

public interface IPlacesService
{
    Task<List<Place>> SearchNearbyAsync(
        double latitude,
        double longitude,
        int radiusMeters = 1000,
        PlaceCategory? category = null,
        string? keyword = null,
        CancellationToken cancellationToken = default);
}
