using XamlPages = ScrollViewDemos.Views.XAML;
using CodePages = ScrollViewDemos.Views.Code;

namespace ScrollViewDemos.Models;

// The demo pages shown on the home page, grouped by category.
public static class DemoCatalog
{
    public static List<DemoGroup> Groups { get; }

    static DemoCatalog()
    {
        var root = new DemoCategory("ScrollView as the root layout", AccentColor("Blue"));
        var child = new DemoCategory("ScrollView as a child layout", AccentColor("Teal"));

        Groups =
        [
            new(root,
            [
                new("Color list in XAML", "Scroll a BindableLayout of every named color", MaterialIcons.Palette, typeof(XamlPages.ColorListPage), root),
                new("Color list in code", "Build the same page in C#", MaterialIcons.DataObject, typeof(CodePages.ColorListPage), root),
            ]),
            new(child,
            [
                new("The Black Cat in XAML", "Scroll a story in a Grid row, with ScrollToAsync", MaterialIcons.MenuBook, typeof(XamlPages.BlackCatPage), child),
                new("The Black Cat in code", "Build the same page in C#", MaterialIcons.DataObject, typeof(CodePages.BlackCatPage), child),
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
