namespace NearbyPlaces.Models;

public class Place
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double Rating { get; set; }
    public PlaceCategory Category { get; set; }
    public double DistanceMeters { get; set; }
    public string? PhotoUrl { get; set; }
    public string? Phone { get; set; }

    public string DistanceFormatted =>
        DistanceMeters < 1000
            ? $"{DistanceMeters:F0} м"
            : $"{DistanceMeters / 1000:F1} км";

    public string RatingFormatted =>
        Rating > 0 ? $"{Rating:F1} ★" : "Немає рейтингу";

    public string CategoryDisplayName => Category switch
    {
        PlaceCategory.Restaurant => "Ресторан",
        PlaceCategory.Cafe => "Кафе",
        PlaceCategory.Bar => "Бар",
        PlaceCategory.Shop => "Магазин",
        PlaceCategory.Pharmacy => "Аптека",
        PlaceCategory.ATM => "Банкомат",
        PlaceCategory.Hospital => "Лікарня",
        PlaceCategory.Hotel => "Готель",
        PlaceCategory.GasStation => "АЗС",
        PlaceCategory.Parking => "Парковка",
        PlaceCategory.Entertainment => "Розваги",
        _ => "Інше"
    };
}
