using System.Globalization;
using SkiaSharp.Views.Maui.Controls;

namespace SkiaSharpDemos;

// Pages that are just a canvas fill their card edge to edge, so the canvas gets the card's
// rounded corners and as much room as possible. Pages with controls get some padding.
public class DemoCardPaddingConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is SKCanvasView ? new Thickness(0) : new Thickness(12);

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
