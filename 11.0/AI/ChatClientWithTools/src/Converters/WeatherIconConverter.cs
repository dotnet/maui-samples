using System.Globalization;

namespace ChatClientWithTools.Converters;

// Shows a Fluent Emoji for a WeatherResult.Condition, such as "Clear", "Clouds", or "Rain".
public class WeatherIconConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        ImageSource.FromFile((value as string)?.ToLowerInvariant() switch
        {
            "clear" => "sun.png",
            "clouds" => "cloud.png",
            "rain" => "cloud_with_rain.png",
            "drizzle" => "sun_behind_rain_cloud.png",
            "thunderstorm" => "cloud_with_lightning_and_rain.png",
            "snow" => "cloud_with_snow.png",
            "mist" or "fog" or "haze" or "smoke" => "fog.png",
            _ => "sun_behind_cloud.png"
        });

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
