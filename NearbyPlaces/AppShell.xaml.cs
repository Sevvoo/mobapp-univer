using NearbyPlaces.Views;

namespace NearbyPlaces;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("PlaceDetailPage", typeof(PlaceDetailPage));
        Routing.RegisterRoute("MapPage", typeof(MapPage));
    }
}
