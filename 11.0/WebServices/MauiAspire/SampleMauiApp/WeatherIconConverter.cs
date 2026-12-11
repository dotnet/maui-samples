using System.Globalization;

namespace SampleMauiApp;

// Picks one of the bundled Fluent Emoji images (Resources/Images/Emoji) for a forecast.
// SampleWebApi returns one of ten summaries; other summaries fall back to the temperature.
public class WeatherIconConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not WeatherForecast forecast)
            return null;

        return forecast.Summary switch
        {
            "Freezing" => "snowflake.png",
            "Bracing" => "wind_face.png",
            "Chilly" => "cloud_with_rain.png",
            "Cool" => "cloud.png",
            "Mild" => "sun_behind_cloud.png",
            "Warm" => "sun_behind_small_cloud.png",
            "Balmy" => "sun.png",
            "Hot" => "sun_with_face.png",
            "Sweltering" => "hot_face.png",
            "Scorching" => "fire.png",
            _ => forecast.TemperatureC switch
            {
                < 0 => "snowflake.png",
                < 10 => "cloud.png",
                < 20 => "sun_behind_cloud.png",
                < 30 => "sun.png",
                _ => "hot_face.png",
            },
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
