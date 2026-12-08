using System.Globalization;

namespace ChatClientWithTools.Converters;

// Shows a Fluent Emoji for each tool, by its function name (see Services/Tools).
public class ToolIconConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        ImageSource.FromFile((value as string) switch
        {
            "get_weather" => "sun_behind_cloud.png",
            "calculate" => "abacus.png",
            "list_files" => "file_folder.png",
            "get_system_info" => "battery.png",
            "set_timer" => "timer_clock.png",
            _ => "hammer_and_wrench.png"
        });

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
