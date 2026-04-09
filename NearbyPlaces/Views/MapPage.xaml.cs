using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using NearbyPlaces.Models;
using NearbyPlaces.ViewModels;

namespace NearbyPlaces.Views;

public partial class MapPage : ContentPage
{
    private readonly MapViewModel _viewModel;

    public MapPage(MapViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        viewModel.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(MapViewModel.Places))
                LoadPins();
        };
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadPins();
    }

    private void LoadPins()
    {
        PlacesMap.Pins.Clear();

        if (_viewModel.Latitude != 0 && _viewModel.Longitude != 0)
        {
            PlacesMap.MoveToRegion(MapSpan.FromCenterAndRadius(
                new Location(_viewModel.Latitude, _viewModel.Longitude),
                Distance.FromKilometers(2)));
        }

        if (_viewModel.Places == null) return;

        foreach (var place in _viewModel.Places)
        {
            var pin = new Pin
            {
                Label = place.Name,
                Address = $"{place.CategoryDisplayName} • {place.DistanceFormatted}",
                Type = PinType.Place,
                Location = new Location(place.Latitude, place.Longitude)
            };
            PlacesMap.Pins.Add(pin);
        }
    }
}
