namespace SwipeViewDemos.Models;

// The demo pages shown on the home page, grouped by category.
public static class DemoCatalog
{
    public static List<DemoGroup> Groups { get; }

    static DemoCatalog()
    {
        var items = new DemoCategory("Swipe items", AccentColor("Orange"));
        var behavior = new DemoCategory("Swipe behavior", AccentColor("Violet"));
        var code = new DemoCategory("Events and methods", AccentColor("Teal"));

        Groups =
        [
            new(items,
            [
                new("Swipe direction", "Reveal different items in each of the four directions", MaterialIcons.Swipe, typeof(SwipeViewDirectionPage), items),
                new("Shared swipe items", "Reuse a SwipeItems collection from resources", MaterialIcons.Layers, typeof(SwipeViewResourcePage), items),
                new("Custom swipe items", "Show any view as a swipe item with SwipeItemView", MaterialIcons.DashboardCustomize, typeof(SwipeViewCustomItemPage), items),
                new("Icon and text colors", "Theme swipe items with IconColor and TextColor", MaterialIcons.Palette, typeof(SwipeViewItemColorsPage), items),
            ]),
            new(behavior,
            [
                new("Mode and behavior", "Reveal or execute, then close or remain open", MaterialIcons.Tune, typeof(SwipeViewModeBehaviorPage), behavior),
                new("Swipe threshold", "Set how far a swipe travels to reveal the items", MaterialIcons.Straighten, typeof(SwipeViewThresholdPage), behavior),
            ]),
            new(code,
            [
                new("Swipe events", "Follow SwipeStarted, SwipeChanging, and SwipeEnded", MaterialIcons.Bolt, typeof(SwipeViewEventsPage), code),
                new("Open and close", "Open and close a SwipeView from code", MaterialIcons.Code, typeof(SwipeViewProgrammaticPage), code),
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
