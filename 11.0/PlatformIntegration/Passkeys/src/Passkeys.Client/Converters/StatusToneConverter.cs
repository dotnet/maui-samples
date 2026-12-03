using System.Globalization;

namespace Passkeys.Client.Converters;

public enum StatusTone
{
    None,
    Info,
    Success,
    Warning,
    Error,
}

// Colors the status message that PasskeysViewModel logs, based on the text of that message.
public class StatusToneConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string status || string.IsNullOrWhiteSpace(status))
        {
            return StatusTone.None;
        }

        if (status.Contains("Exception:", StringComparison.Ordinal) ||
            status.Contains("Network error:", StringComparison.Ordinal))
        {
            return StatusTone.Error;
        }

        if (status.Contains("Canceled", StringComparison.Ordinal) ||
            status.Contains("not supported", StringComparison.Ordinal))
        {
            return StatusTone.Warning;
        }

        if (status.Contains("Signed in", StringComparison.Ordinal) ||
            status.Contains("Passkey created", StringComparison.Ordinal))
        {
            return StatusTone.Success;
        }

        return StatusTone.Info;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
