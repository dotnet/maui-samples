using System.Globalization;
using SkiaSharpDemos.Models;

namespace SkiaSharpDemos;

// Looks up a demo page in DemoCatalog and returns its category name or description.
public class DemoInfoConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        DemoInfo? demo = value is null ? null : DemoCatalog.Find(value.GetType());
        return parameter as string switch
        {
            "Category" => demo?.Category.Name,
            "Description" => demo?.Description,
            _ => null
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
