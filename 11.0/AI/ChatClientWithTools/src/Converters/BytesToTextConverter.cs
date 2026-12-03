using System.Globalization;

namespace ChatClientWithTools.Converters;

// Formats a size in bytes as "12.3 GB". Zero or less (not reported) shows a dash.
public class BytesToTextConverter : IValueConverter
{
    static readonly string[] Units = ["B", "KB", "MB", "GB", "TB"];

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var size = System.Convert.ToDouble(value ?? 0, culture);
        if (size <= 0)
            return "—";

        var unit = 0;
        while (size >= 1024 && unit < Units.Length - 1)
        {
            size /= 1024;
            unit++;
        }
        return unit == 0 ? $"{size:N0} {Units[unit]}" : $"{size:N1} {Units[unit]}";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
