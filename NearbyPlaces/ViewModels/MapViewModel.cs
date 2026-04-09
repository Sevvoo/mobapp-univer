using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using NearbyPlaces.Models;

namespace NearbyPlaces.ViewModels;

[QueryProperty(nameof(Places), "Places")]
[QueryProperty(nameof(Latitude), "Latitude")]
[QueryProperty(nameof(Longitude), "Longitude")]
public partial class MapViewModel : ObservableObject
{
    [ObservableProperty]
    private List<Place>? _places;

    [ObservableProperty]
    private double _latitude;

    [ObservableProperty]
    private double _longitude;
}
