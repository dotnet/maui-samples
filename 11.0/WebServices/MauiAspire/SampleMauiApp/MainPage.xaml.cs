using System.Collections.ObjectModel;
using SampleMauiApp.Services;

namespace SampleMauiApp;

public partial class MainPage : ContentPage
{
    private readonly IWeatherService _weatherService;
    public ObservableCollection<WeatherForecast> WeatherData { get; set; } = new();

    // Shows the "Couldn't reach webapi" card. WeatherService returns no forecasts when the API can't be reached.
    public bool LoadFailed
    {
        get => _loadFailed;
        set { _loadFailed = value; OnPropertyChanged(); }
    }
    private bool _loadFailed;

    public MainPage(IWeatherService weatherService)
    {
        _weatherService = weatherService;
        InitializeComponent();
        BindingContext = this;
    }

    private async void OnCounterClicked(object sender, EventArgs e)
    {
        try
        {
            StatusLabel.Text = "Loading weather data...";
            LoadWeatherBtn.IsEnabled = false;

            var weatherData = await _weatherService.GetWeatherForecastAsync();

            WeatherData.Clear();
            foreach (var item in weatherData)
            {
                WeatherData.Add(item);
            }

            StatusLabel.Text = weatherData.Length > 0
                ? $"Loaded {weatherData.Length} weather forecasts"
                : "No weather data available";
            LoadFailed = weatherData.Length == 0;
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Error: {ex.Message}";
            LoadFailed = true;
        }
        finally
        {
            LoadWeatherBtn.IsEnabled = true;
        }
    }
}

