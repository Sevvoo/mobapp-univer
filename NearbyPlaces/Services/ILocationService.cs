namespace NearbyPlaces.Services;

public interface ILocationService
{
    Task<Location?> GetCurrentLocationAsync(CancellationToken cancellationToken = default);
    Task<bool> CheckAndRequestPermissionAsync();
}
