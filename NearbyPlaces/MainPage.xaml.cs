using NearbyPlaces.ViewModels;

namespace NearbyPlaces;

public partial class MainPage : ContentPage
{
    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;

        CategoryPicker.SelectedIndexChanged += (s, e) =>
        {
            if (CategoryPicker.SelectedItem is CategoryOption option)
                viewModel.SelectedCategory = option.Value;
        };

        RadiusPicker.SelectedIndexChanged += (s, e) =>
        {
            if (RadiusPicker.SelectedItem is RadiusOption option)
                viewModel.SearchRadius = option.Value;
        };

        RadiusPicker.SelectedIndex = 1; // default 1km
    }
}
