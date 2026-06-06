using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using SkyWatch.Models;

namespace SkyWatch.Services;

public class WeatherService
{
    private static readonly HttpClient _http = new();

    private const string GeoUrl = "https://geocoding-api.open-meteo.com/v1/search";
    private const string ForecastUrl = "https://api.open-meteo.com/v1/forecast";

    public async Task<(double Lat, double Lon, string Name, string Country)?> GetCoordinatesAsync(string city)
    {
        var url = $"{GeoUrl}?name={Uri.EscapeDataString(city)}&count=1&language=ru&format=json";
        var result = await _http.GetFromJsonAsync<GeoSearchResult>(url);
        var loc = result?.Results?.FirstOrDefault();
        if (loc == null) return null;
        return (loc.Latitude, loc.Longitude, loc.Name, loc.Country);
    }

    public async Task<(CityWeather Current, List<DailyForecast> Forecast, List<HourlyPoint> Hourly)>
        GetWeatherAsync(double lat, double lon, string cityName, string country)
    {
        var url = $"{ForecastUrl}?latitude={lat.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
                  $"&longitude={lon.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
                  "&current=temperature_2m,relative_humidity_2m,apparent_temperature,weather_code,wind_speed_10m,surface_pressure" +
                  "&hourly=temperature_2m&forecast_hours=24" +
                  "&daily=weather_code,temperature_2m_max,temperature_2m_min" +
                  "&timezone=auto&forecast_days=7";

        var resp = await _http.GetFromJsonAsync<ForecastResponse>(url)
                   ?? throw new Exception("Нет данных от API");

        var cur = resp.Current!;
        var (desc, icon) = WeatherCodeMapper.Get(cur.WeatherCode);

        var current = new CityWeather
        {
            CityName = cityName,
            Country = country,
            Temperature = Math.Round(cur.Temperature, 1),
            FeelsLike = Math.Round(cur.FeelsLike, 1),
            Humidity = cur.Humidity,
            WindSpeed = Math.Round(cur.WindSpeed, 1),
            Pressure = Math.Round(cur.Pressure),
            Description = desc,
            Icon = icon,
            UpdatedAt = DateTime.Now
        };

        var daily = resp.Daily!;
        var forecast = new List<DailyForecast>();
        for (int i = 0; i < daily.Time.Count; i++)
        {
            var date = DateTime.Parse(daily.Time[i]);
            var (dDesc, dIcon) = WeatherCodeMapper.Get(daily.WeatherCode[i]);
            forecast.Add(new DailyForecast
            {
                DayName = i == 0 ? "Сегодня" : i == 1 ? "Завтра" : date.ToString("ddd", new System.Globalization.CultureInfo("ru-RU")),
                Date = date.ToString("dd MMM", new System.Globalization.CultureInfo("ru-RU")),
                TempMax = Math.Round(daily.TempMax[i], 1),
                TempMin = Math.Round(daily.TempMin[i], 1),
                Icon = dIcon,
                Description = dDesc
            });
        }

        var hourly = resp.Hourly!;
        var hourlyPoints = new List<HourlyPoint>();
        for (int i = 0; i < hourly.Time.Count; i++)
        {
            var t = DateTime.Parse(hourly.Time[i]);
            hourlyPoints.Add(new HourlyPoint
            {
                Hour = t.ToString("HH:mm"),
                Temperature = hourly.Temperature[i]
            });
        }

        return (current, forecast, hourlyPoints);
    }
}
