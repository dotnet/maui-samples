namespace CheckBoxDemos.Models;

// The demo pages shown on the home page, grouped by category.
public static class DemoCatalog
{
    public static List<DemoGroup> Groups { get; }

    static DemoCatalog()
    {
        var events = new DemoCategory("Event handlers", AccentColor("Violet"));
        var noCode = new DemoCategory("Visual states and triggers", AccentColor("Teal"));

        Groups =
        [
            new(events,
            [
                new("CheckBox in XAML", "Handle CheckedChanged to style text", MaterialIcons.Code, typeof(BasicCheckBoxXAMLPage), events),
                new("CheckBox in code", "Build the same page in C#", MaterialIcons.DataObject, typeof(BasicCheckBoxCodePage), events),
            ]),
            new(noCode,
            [
                new("Visual states", "Change the color in the IsChecked state", MaterialIcons.Palette, typeof(BasicCheckBoxVisualStatesPage), noCode),
                new("Data binding", "Style text with a DataTrigger, no code", MaterialIcons.Link, typeof(BasicCheckBoxBindingsPage), noCode),
            ]),
        ];
    }

    public static int DemoCount => Groups.Sum(group => group.Demos.Count);

    static Color AccentColor(string key) =>
        Application.Current?.Resources.TryGetValue(key, out var value) == true && value is Color color
            ? color
            : Colors.Gray;
}

public class DemoCategory
{
    public DemoCategory(string name, Color accent)
    {
        Name = name;
        AccentBrush = new SolidColorBrush(accent);
    }

    public string Name { get; }
    public Brush AccentBrush { get; }
}

public class DemoInfo
{
    public DemoInfo(string title, string description, string glyph, Type pageType, DemoCategory category)
    {
        Title = title;
        Description = description;
        Glyph = glyph;
        PageType = pageType;
        Category = category;
    }

    public string Title { get; }
    public string Description { get; }
    public string Glyph { get; }
    public Type PageType { get; }
    public DemoCategory Category { get; }
}

public class DemoGroup
{
    public DemoGroup(DemoCategory category, List<DemoInfo> demos)
    {
        Category = category;
        Demos = demos;
    }

    public DemoCategory Category { get; }
    public List<DemoInfo> Demos { get; }
}
