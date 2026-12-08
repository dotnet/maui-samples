namespace TabbedPageWithNavigationPage;

// Sample data for the appointment lists. When and WhenDetail are shown in the left column,
// for example "09:00" and "15 min", or "Tue" and "10:00".
public class Appointment
{
    public required string When { get; init; }
    public required string WhenDetail { get; init; }
    public required string Title { get; init; }
    public required string Detail { get; init; }
    public required Color Accent { get; init; }
}

public static class SampleData
{
    static readonly Color Violet = Color.FromArgb("#7C5CFF");
    static readonly Color Amber = Color.FromArgb("#F59E0B");
    static readonly Color Teal = Color.FromArgb("#0D9488");
    static readonly Color Pink = Color.FromArgb("#EC4899");
    static readonly Color Blue = Color.FromArgb("#3B82F6");

    public static IReadOnlyList<Appointment> Today { get; } =
    [
        new() { When = "09:00", WhenDetail = "15 min", Title = "Team stand-up", Detail = "Video call", Accent = Violet },
        new() { When = "12:30", WhenDetail = "1 h", Title = "Lunch with Sam", Detail = "Café Lumen", Accent = Amber },
        new() { When = "15:00", WhenDetail = "45 min", Title = "Dentist", Detail = "Dr. Patel, Main Street", Accent = Teal },
        new() { When = "18:30", WhenDetail = "1 h", Title = "Yoga class", Detail = "Studio 4", Accent = Pink },
    ];

    public static IReadOnlyList<Appointment> ThisWeek { get; } =
    [
        new() { When = "Tue", WhenDetail = "10:00", Title = "Design review", Detail = "Room 2.14", Accent = Blue },
        new() { When = "Wed", WhenDetail = "14:00", Title = "1:1 with Alex", Detail = "Coffee corner", Accent = Violet },
        new() { When = "Thu", WhenDetail = "09:30", Title = "Car service", Detail = "City Garage", Accent = Teal },
        new() { When = "Fri", WhenDetail = "19:00", Title = "Movie night", Detail = "Riverside Cinema", Accent = Pink },
    ];

    public static IReadOnlyList<Appointment> Upcoming { get; } =
    [
        new() { When = "Dec 8", WhenDetail = "11:00", Title = "Quarterly planning", Detail = "Main office", Accent = Blue },
        new() { When = "Dec 12", WhenDetail = "18:00", Title = "Holiday party", Detail = "Rooftop bar", Accent = Amber },
        new() { When = "Dec 19", WhenDetail = "09:00", Title = "Eye exam", Detail = "VisionCare", Accent = Teal },
        new() { When = "Jan 6", WhenDetail = "10:00", Title = "Team offsite", Detail = "Lakeside Lodge", Accent = Violet },
    ];
}
