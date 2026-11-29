using IndicatorViewDemos.Views;

namespace IndicatorViewDemos.Models;

// The demo pages shown on the home page, grouped by category.
public static class DemoCatalog
{
    public static List<DemoGroup> Groups { get; }

    static DemoCatalog()
    {
        var basics = new DemoCategory("Basics", AccentColor("Orange"));
        var appearance = new DemoCategory("Appearance", AccentColor("Violet"));

        Groups =
        [
            new(basics,
            [
                new("Basic IndicatorView", "Connect indicators to a CarouselView", MaterialIcons.ViewCarousel, typeof(BasicIndicatorViewPage), basics),
            ]),
            new(appearance,
            [
                new("Templated IndicatorView", "Draw each indicator with a DataTemplate", MaterialIcons.MoreHoriz, typeof(TemplatedIndicatorViewPage), appearance),
                new("Configurable IndicatorView", "Change color, shape, size, and MaximumVisible", MaterialIcons.Tune, typeof(ConfigurableIndicatorViewPage), appearance),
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
