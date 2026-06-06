using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using SkyWatch.Commands;
using SkyWatch.Models;
using SkyWatch.Services;

namespace SkyWatch.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly WeatherService _service = new();
    private readonly DispatcherTimer _timer;

    // ── State ──────────────────────────────────────────────────────────────
    private bool _isLoading;
    public bool IsLoading { get => _isLoading; set => Set(ref _isLoading, value); }

    private string _errorMessage = "";
    public string ErrorMessage { get => _errorMessage; set => Set(ref _errorMessage, value); }

    private bool _hasError;
    public bool HasError { get => _hasError; set => Set(ref _hasError, value); }

    // ── Search ─────────────────────────────────────────────────────────────
    private string _searchText = "";
    public string SearchText { get => _searchText; set => Set(ref _searchText, value); }

    // ── City chips ─────────────────────────────────────────────────────────
    public ObservableCollection<string> CityList { get; } = new();

    private string? _selectedCity;
    public string? SelectedCity { get => _selectedCity; set => Set(ref _selectedCity, value); }

    // ── Current weather ────────────────────────────────────────────────────
    private CityWeather? _current;
    public CityWeather? Current { get => _current; set => Set(ref _current, value); }

    // ── 7-day forecast ─────────────────────────────────────────────────────
    public ObservableCollection<DailyForecast> Forecast { get; } = new();

    // ── Chart ──────────────────────────────────────────────────────────────
    private ISeries[] _chartSeries = Array.Empty<ISeries>();
    public ISeries[] ChartSeries { get => _chartSeries; set => Set(ref _chartSeries, value); }

    private Axis[] _xAxes = Array.Empty<Axis>();
    public Axis[] XAxes { get => _xAxes; set => Set(ref _xAxes, value); }

    private Axis[] _yAxes = Array.Empty<Axis>();
    public Axis[] YAxes { get => _yAxes; set => Set(ref _yAxes, value); }

    // ── Commands ───────────────────────────────────────────────────────────
    public ICommand AddCityCommand { get; }
    public ICommand SelectCityCommand { get; }
    public ICommand RemoveCityCommand { get; }
    public ICommand RefreshCommand { get; }

    // ── City coords cache ──────────────────────────────────────────────────
    private readonly Dictionary<string, (double Lat, double Lon, string Country)> _coords = new();

    public MainViewModel()
    {
        AddCityCommand = new RelayCommand(async _ => await AddCityAsync());
        SelectCityCommand = new RelayCommand(async p => await SelectCityAsync(p as string));
        RemoveCityCommand = new RelayCommand(p => RemoveCity(p as string));
        RefreshCommand = new RelayCommand(async _ => await RefreshAsync());

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMinutes(10) };
        _timer.Tick += async (_, _) => await RefreshAsync();
        _timer.Start();

        _ = AddCityAsync("Москва");
    }

    private async Task AddCityAsync(string? name = null)
    {
        var city = name ?? SearchText.Trim();
        if (string.IsNullOrWhiteSpace(city)) return;

        SearchText = "";
        IsLoading = true;
        HasError = false;

        try
        {
            var geo = await _service.GetCoordinatesAsync(city);
            if (geo == null) { ShowError($"Город «{city}» не найден"); return; }

            var key = geo.Value.Name;
            if (!_coords.ContainsKey(key))
            {
                _coords[key] = (geo.Value.Lat, geo.Value.Lon, geo.Value.Country);
                CityList.Add(key);
            }

            SelectedCity = key;
            await LoadWeatherAsync(key);
        }
        catch (Exception ex) { ShowError($"Ошибка: {ex.Message}"); }
        finally { IsLoading = false; }
    }

    private async Task SelectCityAsync(string? city)
    {
        if (city == null) return;
        SelectedCity = city;
        await LoadWeatherAsync(city);
    }

    private void RemoveCity(string? city)
    {
        if (city == null) return;
        _coords.Remove(city);
        CityList.Remove(city);
        if (SelectedCity == city)
        {
            SelectedCity = CityList.FirstOrDefault();
            if (SelectedCity != null)
                _ = LoadWeatherAsync(SelectedCity);
        }
    }

    private async Task RefreshAsync()
    {
        if (SelectedCity != null)
            await LoadWeatherAsync(SelectedCity);
    }

    private async Task LoadWeatherAsync(string city)
    {
        if (!_coords.TryGetValue(city, out var geo)) return;

        IsLoading = true;
        HasError = false;
        try
        {
            var (cur, forecast, hourly) = await _service.GetWeatherAsync(geo.Lat, geo.Lon, city, geo.Country);
            Current = cur;

            Forecast.Clear();
            foreach (var d in forecast) Forecast.Add(d);

            BuildChart(hourly);
        }
        catch (Exception ex) { ShowError($"Ошибка загрузки: {ex.Message}"); }
        finally { IsLoading = false; }
    }

    private void BuildChart(List<HourlyPoint> points)
    {
        var values = points.Select(p => p.Temperature).ToArray();
        var labels = points.Select(p => p.Hour).ToArray();

        ChartSeries = new ISeries[]
        {
            new LineSeries<double>
            {
                Values = values,
                Name = "Температура",
                Stroke = new SolidColorPaint(SKColor.Parse("#74C0FC"), 2.5f),
                GeometryStroke = new SolidColorPaint(SKColor.Parse("#74C0FC"), 2),
                GeometryFill = new SolidColorPaint(SKColor.Parse("#1A2A3A")),
                Fill = new LinearGradientPaint(
                    new[] { SKColor.Parse("#3374C0FC"), SKColor.Parse("#0074C0FC") },
                    new SKPoint(0, 0), new SKPoint(0, 1)),
                GeometrySize = 6,
                LineSmoothness = 0.5
            }
        };

        XAxes = new Axis[]
        {
            new Axis
            {
                Labels = labels,
                LabelsPaint = new SolidColorPaint(SKColor.Parse("#8899AA")),
                TextSize = 10,
                SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#1E2E3E")),
                LabelsRotation = -30
            }
        };

        YAxes = new Axis[]
        {
            new Axis
            {
                LabelsPaint = new SolidColorPaint(SKColor.Parse("#8899AA")),
                TextSize = 10,
                SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#1E2E3E")),
                Labeler = v => $"{v:F0}°"
            }
        };
    }

    private void ShowError(string msg)
    {
        ErrorMessage = msg;
        HasError = true;
    }
}
