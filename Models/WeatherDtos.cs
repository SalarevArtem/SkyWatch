using System.Text.Json.Serialization;

namespace SkyWatch.Models;

public class GeoSearchResult
{
    [JsonPropertyName("results")]
    public List<GeoLocation>? Results { get; set; }
}

public class GeoLocation
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }

    [JsonPropertyName("country")]
    public string Country { get; set; } = "";

    [JsonPropertyName("admin1")]
    public string? Region { get; set; }
}

public class ForecastResponse
{
    [JsonPropertyName("current")]
    public CurrentWeatherDto? Current { get; set; }

    [JsonPropertyName("hourly")]
    public HourlyDto? Hourly { get; set; }

    [JsonPropertyName("daily")]
    public DailyDto? Daily { get; set; }
}

public class CurrentWeatherDto
{
    [JsonPropertyName("temperature_2m")]
    public double Temperature { get; set; }

    [JsonPropertyName("relative_humidity_2m")]
    public int Humidity { get; set; }

    [JsonPropertyName("wind_speed_10m")]
    public double WindSpeed { get; set; }

    [JsonPropertyName("surface_pressure")]
    public double Pressure { get; set; }

    [JsonPropertyName("weather_code")]
    public int WeatherCode { get; set; }

    [JsonPropertyName("apparent_temperature")]
    public double FeelsLike { get; set; }
}

public class HourlyDto
{
    [JsonPropertyName("time")]
    public List<string> Time { get; set; } = new();

    [JsonPropertyName("temperature_2m")]
    public List<double> Temperature { get; set; } = new();
}

public class DailyDto
{
    [JsonPropertyName("time")]
    public List<string> Time { get; set; } = new();

    [JsonPropertyName("temperature_2m_max")]
    public List<double> TempMax { get; set; } = new();

    [JsonPropertyName("temperature_2m_min")]
    public List<double> TempMin { get; set; } = new();

    [JsonPropertyName("weather_code")]
    public List<int> WeatherCode { get; set; } = new();
}
