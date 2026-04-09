namespace NearbyPlaces.Services;

public class LocationService : ILocationService
{
    public async Task<bool> CheckAndRequestPermissionAsync()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

        if (status == PermissionStatus.Granted)
            return true;

        if (Permissions.ShouldShowRationale<Permissions.LocationWhenInUse>())
        {
            await Shell.Current.DisplayAlert(
                "Геолокація",
                "Додаток потребує доступу до вашого місцезнаходження для пошуку закладів поблизу.",
                "OK");
        }

        status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
        return status == PermissionStatus.Granted;
    }

    public async Task<Location?> GetCurrentLocationAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            var location = await Geolocation.Default.GetLocationAsync(request, cancellationToken);
            return location;
        }
        catch (FeatureNotSupportedException)
        {
            await Shell.Current.DisplayAlert("Помилка", "Геолокація не підтримується на цьому пристрої.", "OK");
            return null;
        }
        catch (FeatureNotEnabledException)
        {
            await Shell.Current.DisplayAlert("Помилка", "Увімкніть геолокацію в налаштуваннях пристрою.", "OK");
            return null;
        }
        catch (PermissionException)
        {
            await Shell.Current.DisplayAlert("Помилка", "Немає дозволу на використання геолокації.", "OK");
            return null;
        }
    }
}
