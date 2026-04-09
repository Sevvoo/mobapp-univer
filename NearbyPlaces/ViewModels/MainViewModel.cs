using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NearbyPlaces.Models;
using NearbyPlaces.Services;

namespace NearbyPlaces.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ILocationService _locationService;
    private readonly IPlacesService _placesService;
    private CancellationTokenSource? _searchCts;

    public MainViewModel(ILocationService locationService, IPlacesService placesService)
    {
        _locationService = locationService;
        _placesService = placesService;
    }

    [ObservableProperty]
    private ObservableCollection<Place> _places = [];

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _hasNoResults;

    [ObservableProperty]
    private string _statusMessage = "Натисніть «Пошук» для знаходження закладів поблизу";

    [ObservableProperty]
    private PlaceCategory? _selectedCategory;

    [ObservableProperty]
    private int _searchRadius = 1000;

    [ObservableProperty]
    private string _searchKeyword = string.Empty;

    [ObservableProperty]
    private double _currentLatitude;

    [ObservableProperty]
    private double _currentLongitude;

    [ObservableProperty]
    private bool _hasLocation;

    public List<CategoryOption> Categories { get; } =
    [
        new("Всі", null),
        new("Ресторани", PlaceCategory.Restaurant),
        new("Кафе", PlaceCategory.Cafe),
        new("Бари", PlaceCategory.Bar),
        new("Магазини", PlaceCategory.Shop),
        new("Аптеки", PlaceCategory.Pharmacy),
        new("Банкомати", PlaceCategory.ATM),
        new("Лікарні", PlaceCategory.Hospital),
        new("Готелі", PlaceCategory.Hotel),
        new("АЗС", PlaceCategory.GasStation),
        new("Парковки", PlaceCategory.Parking),
        new("Розваги", PlaceCategory.Entertainment)
    ];

    public List<RadiusOption> RadiusOptions { get; } =
    [
        new("500 м", 500),
        new("1 км", 1000),
        new("2 км", 2000),
        new("5 км", 5000)
    ];

    [RelayCommand]
    private async Task SearchAsync()
    {
        _searchCts?.Cancel();
        _searchCts = new CancellationTokenSource();
        var token = _searchCts.Token;

        IsLoading = true;
        HasNoResults = false;
        StatusMessage = "Визначення місцезнаходження...";

        try
        {
            var hasPermission = await _locationService.CheckAndRequestPermissionAsync();
            if (!hasPermission)
            {
                StatusMessage = "Немає дозволу на геолокацію";
                IsLoading = false;
                return;
            }

            var location = await _locationService.GetCurrentLocationAsync(token);
            if (location == null)
            {
                StatusMessage = "Не вдалося визначити місцезнаходження";
                IsLoading = false;
                return;
            }

            CurrentLatitude = location.Latitude;
            CurrentLongitude = location.Longitude;
            HasLocation = true;

            StatusMessage = "Пошук закладів...";

            var results = await _placesService.SearchNearbyAsync(
                location.Latitude,
                location.Longitude,
                SearchRadius,
                SelectedCategory,
                string.IsNullOrWhiteSpace(SearchKeyword) ? null : SearchKeyword,
                token);

            token.ThrowIfCancellationRequested();

            Places = new ObservableCollection<Place>(results);
            HasNoResults = Places.Count == 0;
            StatusMessage = Places.Count > 0
                ? $"Знайдено {Places.Count} закладів"
                : "Нічого не знайдено. Спробуйте збільшити радіус.";
        }
        catch (OperationCanceledException)
        {
            // Search was cancelled
        }
        catch (HttpRequestException)
        {
            StatusMessage = "Помилка мережі. Перевірте інтернет-з'єднання.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Помилка: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task OpenPlaceDetailAsync(Place place)
    {
        var parameters = new Dictionary<string, object> { { "Place", place } };
        await Shell.Current.GoToAsync("PlaceDetailPage", parameters);
    }

    [RelayCommand]
    private async Task OpenMapAsync()
    {
        if (!HasLocation) return;

        var parameters = new Dictionary<string, object>
        {
            { "Places", Places.ToList() },
            { "Latitude", CurrentLatitude },
            { "Longitude", CurrentLongitude }
        };
        await Shell.Current.GoToAsync("MapPage", parameters);
    }
}

public record CategoryOption(string Name, PlaceCategory? Value);
public record RadiusOption(string Name, int Value);
