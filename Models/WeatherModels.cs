namespace SkyWatch.Models;

public class CityWeather
{
    public string CityName { get; set; } = "";
    public string Country { get; set; } = "";
    public double Temperature { get; set; }
    public double FeelsLike { get; set; }
    public int Humidity { get; set; }
    public double WindSpeed { get; set; }
    public double Pressure { get; set; }
    public string Description { get; set; } = "";
    public string Icon { get; set; } = "🌤";
    public DateTime UpdatedAt { get; set; }
}

public class DailyForecast
{
    public string DayName { get; set; } = "";
    public string Date { get; set; } = "";
    public double TempMax { get; set; }
    public double TempMin { get; set; }
    public string Icon { get; set; } = "🌤";
    public string Description { get; set; } = "";
}

public class HourlyPoint
{
    public string Hour { get; set; } = "";
    public double Temperature { get; set; }
}
