using System.Globalization;

namespace Weather;

// Turns an OpenWeatherMap icon code, such as "01d" or "10n", into one of the
// bundled weather images. See https://openweathermap.org/weather-conditions.
public class WeatherIconConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        string icon = value as string ?? string.Empty;
        bool isNight = icon.EndsWith('n');

        return icon.Length < 2 ? "weather_clouds.png" : icon[..2] switch
        {
            "01" => isNight ? "weather_clear_night.png" : "weather_clear_day.png",
            "02" => "weather_few_clouds.png",
            "03" => "weather_scattered_clouds.png",
            "09" => "weather_shower_rain.png",
            "10" => "weather_rain.png",
            "11" => "weather_thunderstorm.png",
            "13" => "weather_snow.png",
            "50" => "weather_mist.png",
            _ => "weather_clouds.png",
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
