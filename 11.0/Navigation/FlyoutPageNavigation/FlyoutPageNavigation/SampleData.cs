namespace FlyoutPageNavigation;

// Made-up data for the detail pages, so the FlyoutPage looks like a real app.
public record Contact(string Name, string Phone, string AccentKey)
{
    public string Initials => string.Concat(Name.Split(' ').Select(part => part[0]));

    public Brush Accent => AppResources.Color(AccentKey);
}

public record TodoItem(string Title, string Details, bool IsDone);

public record Reminder(string Title, string When, string Glyph, string AccentKey)
{
    public Brush Accent => AppResources.Color(AccentKey);
}

public static class SampleData
{
    public static IReadOnlyList<Contact> Contacts { get; } =
    [
        new("Amelia Chen", "+1 (425) 555-0142", "DeepViolet"),
        new("Diego Fernández", "+1 (206) 555-0178", "DeepBlue"),
        new("Priya Natarajan", "+1 (425) 555-0119", "DeepTeal"),
        new("Tom Becker", "+1 (360) 555-0163", "DeepRose"),
        new("Sara Lindqvist", "+1 (206) 555-0105", "DeepPink"),
        new("Kwame Mensah", "+1 (425) 555-0187", "DeepBlue"),
    ];

    public static IReadOnlyList<TodoItem> TodoItems { get; } =
    [
        new("Book a dentist appointment", "Personal · Today", true),
        new("Send the project update", "Work · Today", true),
        new("Buy groceries for the weekend", "Errands · Today", false),
        new("Renew passport", "Personal · Friday", false),
        new("Plan the team offsite", "Work · Next week", false),
        new("Water the plants", "Home · Every Sunday", false),
    ];

    public static IReadOnlyList<Reminder> Reminders { get; } =
    [
        new("Pick up the dry cleaning", "Today, 5:00 PM", MaterialIcons.Checkroom, "Teal"),
        new("Call Mom", "Today, 6:30 PM", MaterialIcons.Call, "Rose"),
        new("Team stand-up", "Tomorrow, 9:00 AM", MaterialIcons.Groups, "Blue"),
        new("Pay the electricity bill", "Tomorrow, 12:00 PM", MaterialIcons.ReceiptLong, "Orange"),
        new("Gym session", "Thursday, 7:00 AM", MaterialIcons.FitnessCenter, "Violet"),
        new("Dinner with Sam", "Saturday, 8:00 PM", MaterialIcons.Restaurant, "Pink"),
    ];
}
