namespace CardViewDemo.Models;

// The demo pages shown on the home page, grouped by category.
public static class DemoCatalog
{
    public static List<DemoGroup> Groups { get; }

    static DemoCatalog()
    {
        var create = new DemoCategory("Create a custom control", AccentColor("Teal"));
        var customize = new DemoCategory("Customize appearance", AccentColor("Pink"));

        Groups =
        [
            new(create,
            [
                new("CardView in XAML", "Set the bindable properties of each card", MaterialIcons.Code, typeof(CardViewXamlPage), create),
                new("CardView in code", "Create the same cards in C#", MaterialIcons.DataObject, typeof(CardViewCodePage), create),
            ]),
            new(customize,
            [
                new("ControlTemplate", "Replace the layout with a compact template", MaterialIcons.ViewAgenda, typeof(ControlTemplatePage), customize),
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
