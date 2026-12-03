using System.Globalization;
using TodoSQLite.Models;

namespace TodoSQLite.Converters;

// Summarizes the todo items for the list header: "2 of 5 done", or with
// ConverterParameter="Progress" the fraction of done items for a ProgressBar.
public class TodoSummaryConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var items = value as IEnumerable<TodoItem> ?? [];
        int total = items.Count();
        int done = items.Count(item => item.Done);

        if (parameter as string == "Progress")
            return total == 0 ? 0d : (double)done / total;

        return total == 0 ? "Nothing on your list" : $"{done} of {total} done";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
