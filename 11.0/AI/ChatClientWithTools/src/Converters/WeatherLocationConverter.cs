using System.Globalization;

namespace ChatClientWithTools.Converters;

// When WeatherTool falls back to sample data, it appends a note to the location, such as
// "Seattle (no API key configured)". This splits the note off, so the weather card can show the plain
// location (no parameter), a "Sample data" badge (parameter "Badge"), and whether to show it ("IsSample").
public class WeatherLocationConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var location = value as string ?? string.Empty;
        var noteStart = location.EndsWith(')') ? location.LastIndexOf(" (", StringComparison.Ordinal) : -1;
        var note = noteStart >= 0 ? location[(noteStart + 2)..^1] : null;

        return (parameter as string) switch
        {
            "IsSample" => note is not null,
            "Badge" => note == "no API key configured" ? "Sample data · no weather API key" : $"Sample data · {note}",
            _ => noteStart >= 0 ? location[..noteStart] : location
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
