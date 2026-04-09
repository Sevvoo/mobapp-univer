using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NearbyPlaces.Models;

namespace NearbyPlaces.ViewModels;

[QueryProperty(nameof(Place), "Place")]
public partial class PlaceDetailViewModel : ObservableObject
{
    [ObservableProperty]
    private Place? _place;

    [RelayCommand]
    private async Task OpenInMapsAsync()
    {
        if (Place == null) return;

        var location = new Location(Place.Latitude, Place.Longitude);
        var options = new MapLaunchOptions
        {
            Name = Place.Name,
            NavigationMode = NavigationMode.Default
        };

        try
        {
            await Map.Default.OpenAsync(location, options);
        }
        catch (Exception)
        {
            await Shell.Current.DisplayAlert(
                "Помилка",
                "Не вдалося відкрити карту. Переконайтесь, що у вас встановлено картографічний додаток.",
                "OK");
        }
    }

    [RelayCommand]
    private async Task CallPhoneAsync()
    {
        if (Place?.Phone == null) return;

        try
        {
            PhoneDialer.Default.Open(Place.Phone);
        }
        catch (Exception)
        {
            await Shell.Current.DisplayAlert("Помилка", "Не вдалося здійснити дзвінок.", "OK");
        }
    }
}
