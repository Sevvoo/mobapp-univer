using NearbyPlaces.ViewModels;

namespace NearbyPlaces.Views;

public partial class PlaceDetailPage : ContentPage
{
    public PlaceDetailPage(PlaceDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
