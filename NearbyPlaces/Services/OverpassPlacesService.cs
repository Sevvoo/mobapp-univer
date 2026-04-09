using System.Net.Http.Json;
using System.Text.Json;
using NearbyPlaces.Models;

namespace NearbyPlaces.Services;

public class OverpassPlacesService : IPlacesService
{
    private readonly HttpClient _httpClient;
    private const string OverpassUrl = "https://overpass-api.de/api/interpreter";

    public OverpassPlacesService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Place>> SearchNearbyAsync(
        double latitude,
        double longitude,
        int radiusMeters = 1000,
        PlaceCategory? category = null,
        string? keyword = null,
        CancellationToken cancellationToken = default)
    {
        var osmTags = GetOsmTags(category);
        var query = BuildOverpassQuery(latitude, longitude, radiusMeters, osmTags, keyword);

        var content = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("data", query)
        });

        var response = await _httpClient.PostAsync(OverpassUrl, content, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<OverpassResponse>(cancellationToken: cancellationToken);
        if (json?.Elements == null)
            return [];

        var places = new List<Place>();

        foreach (var element in json.Elements)
        {
            var lat = element.Lat ?? element.Center?.Lat ?? 0;
            var lon = element.Lon ?? element.Center?.Lon ?? 0;

            if (lat == 0 && lon == 0) continue;

            var name = element.Tags?.GetValueOrDefault("name");
            if (string.IsNullOrWhiteSpace(name)) continue;

            var place = new Place
            {
                Id = element.Id.ToString(),
                Name = name,
                Address = BuildAddress(element.Tags),
                Latitude = lat,
                Longitude = lon,
                Category = DetectCategory(element.Tags),
                Phone = element.Tags?.GetValueOrDefault("phone"),
                DistanceMeters = CalculateDistance(latitude, longitude, lat, lon)
            };

            places.Add(place);
        }

        return places.OrderBy(p => p.DistanceMeters).ToList();
    }

    private static string BuildOverpassQuery(
        double lat, double lon, int radius, List<string> tags, string? keyword)
    {
        var tagFilters = string.Join("", tags.Select(t => $"node{t}(around:{radius},{lat.ToString(System.Globalization.CultureInfo.InvariantCulture)},{lon.ToString(System.Globalization.CultureInfo.InvariantCulture)});way{t}(around:{radius},{lat.ToString(System.Globalization.CultureInfo.InvariantCulture)},{lon.ToString(System.Globalization.CultureInfo.InvariantCulture)});"));

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var safeKeyword = keyword.Replace("\"", "");
            tagFilters = $"node[\"name\"~\"{safeKeyword}\",i](around:{radius},{lat.ToString(System.Globalization.CultureInfo.InvariantCulture)},{lon.ToString(System.Globalization.CultureInfo.InvariantCulture)});way[\"name\"~\"{safeKeyword}\",i](around:{radius},{lat.ToString(System.Globalization.CultureInfo.InvariantCulture)},{lon.ToString(System.Globalization.CultureInfo.InvariantCulture)});";
        }

        return $"[out:json][timeout:10];({tagFilters});out center 50;";
    }

    private static List<string> GetOsmTags(PlaceCategory? category) => category switch
    {
        PlaceCategory.Restaurant => ["[\"amenity\"=\"restaurant\"]"],
        PlaceCategory.Cafe => ["[\"amenity\"=\"cafe\"]"],
        PlaceCategory.Bar => ["[\"amenity\"=\"bar\"]", "[\"amenity\"=\"pub\"]"],
        PlaceCategory.Shop => ["[\"shop\"]"],
        PlaceCategory.Pharmacy => ["[\"amenity\"=\"pharmacy\"]"],
        PlaceCategory.ATM => ["[\"amenity\"=\"atm\"]", "[\"amenity\"=\"bank\"]"],
        PlaceCategory.Hospital => ["[\"amenity\"=\"hospital\"]", "[\"amenity\"=\"clinic\"]"],
        PlaceCategory.Hotel => ["[\"tourism\"=\"hotel\"]", "[\"tourism\"=\"hostel\"]"],
        PlaceCategory.GasStation => ["[\"amenity\"=\"fuel\"]"],
        PlaceCategory.Parking => ["[\"amenity\"=\"parking\"]"],
        PlaceCategory.Entertainment => ["[\"leisure\"]", "[\"amenity\"=\"cinema\"]", "[\"amenity\"=\"theatre\"]"],
        _ => ["[\"amenity\"]", "[\"shop\"]", "[\"tourism\"]"]
    };

    private static PlaceCategory DetectCategory(Dictionary<string, string>? tags)
    {
        if (tags == null) return PlaceCategory.Restaurant;

        if (tags.TryGetValue("amenity", out var amenity))
        {
            return amenity switch
            {
                "restaurant" => PlaceCategory.Restaurant,
                "cafe" => PlaceCategory.Cafe,
                "bar" or "pub" => PlaceCategory.Bar,
                "pharmacy" => PlaceCategory.Pharmacy,
                "atm" or "bank" => PlaceCategory.ATM,
                "hospital" or "clinic" => PlaceCategory.Hospital,
                "fuel" => PlaceCategory.GasStation,
                "parking" => PlaceCategory.Parking,
                "cinema" or "theatre" => PlaceCategory.Entertainment,
                _ => PlaceCategory.Restaurant
            };
        }

        if (tags.ContainsKey("shop")) return PlaceCategory.Shop;
        if (tags.ContainsKey("tourism")) return PlaceCategory.Hotel;
        if (tags.ContainsKey("leisure")) return PlaceCategory.Entertainment;

        return PlaceCategory.Restaurant;
    }

    private static string BuildAddress(Dictionary<string, string>? tags)
    {
        if (tags == null) return "";

        var parts = new List<string>();
        if (tags.TryGetValue("addr:street", out var street)) parts.Add(street);
        if (tags.TryGetValue("addr:housenumber", out var house)) parts.Add(house);
        if (tags.TryGetValue("addr:city", out var city)) parts.Add(city);

        return parts.Count > 0 ? string.Join(", ", parts) : "";
    }

    private static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371000;
        var dLat = (lat2 - lat1) * Math.PI / 180;
        var dLon = (lon2 - lon1) * Math.PI / 180;
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }
}

// Overpass API response models
public class OverpassResponse
{
    public List<OverpassElement>? Elements { get; set; }
}

public class OverpassElement
{
    public long Id { get; set; }
    public double? Lat { get; set; }
    public double? Lon { get; set; }
    public OverpassCenter? Center { get; set; }
    public Dictionary<string, string>? Tags { get; set; }
}

public class OverpassCenter
{
    public double Lat { get; set; }
    public double Lon { get; set; }
}
