using System.Globalization;

namespace ShellFlyoutSample;

// Returns the glyph of a FontImageSource, so the flyout item template can show a FlyoutIcon
// as a Label and color it for the selected and unselected states.
public class FontImageSourceGlyphConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => (value as FontImageSource)?.Glyph;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
