using BrushesDemos.Views;
using GradientStop = Microsoft.Maui.Controls.GradientStop;

namespace BrushesDemos.Models;

// The demo pages shown on the home page, grouped by category.
public static class DemoCatalog
{
    public static IReadOnlyList<DemoGroup> Groups { get; } =
    [
        new("Brush types",
        [
            new("SolidColorBrush", "Paint with a single color", MaterialIcons.FormatColorFill, typeof(SolidColorBrushDemoPage),
                new SolidColorBrush(Color.FromArgb("#7C5CFF"))),
            new("All solid color brushes", "Every predefined brush, such as Brush.Indigo", MaterialIcons.Palette, typeof(AllSolidColorBrushesDemoPage),
                Gradient(new LinearGradientBrush { EndPoint = new Point(1, 0) }, "#F43F5E", "#F59E0B", "#16A34A", "#3B82F6")),
            new("LinearGradientBrush", "Blend colors along a line", MaterialIcons.Gradient, typeof(LinearGradientBrushDemoPage),
                Gradient(new LinearGradientBrush(), "#F59E0B", "#16A34A")),
            new("RadialGradientBrush", "Blend colors out from a center point", MaterialIcons.BlurOn, typeof(RadialGradientBrushDemoPage),
                Gradient(new RadialGradientBrush { Radius = 0.75 }, "#F43F5E", "#1D4ED8")),
        ]),
        new("Techniques",
        [
            new("Update brushes at runtime", "Replace brushes from code every second", MaterialIcons.Refresh, typeof(UpdateBrushDemoPage),
                Gradient(new LinearGradientBrush(), "#0D9488", "#3B82F6")),
            new("CSS gradients", "Define gradients in a style sheet", MaterialIcons.Code, typeof(CSSDemoPage),
                Gradient(new LinearGradientBrush { EndPoint = new Point(1, 0) }, "#EA580C", "#EC4899")),
        ]),
    ];

    public static int DemoCount => Groups.Sum(group => group.Count);

    static GradientBrush Gradient(GradientBrush brush, params string[] colors)
    {
        for (int i = 0; i < colors.Length; i++)
        {
            brush.GradientStops.Add(new GradientStop(Color.FromArgb(colors[i]), i / (float)(colors.Length - 1)));
        }

        return brush;
    }
}

public class DemoInfo
{
    public DemoInfo(string title, string description, string glyph, Type pageType, Brush tile)
    {
        Title = title;
        Description = description;
        Glyph = glyph;
        PageType = pageType;
        Tile = tile;
    }

    public string Title { get; }
    public string Description { get; }
    public string Glyph { get; }
    public Type PageType { get; }

    // The icon tile is painted with a brush of the kind the demo shows.
    public Brush Tile { get; }
}

public class DemoGroup : List<DemoInfo>
{
    public DemoGroup(string name, IEnumerable<DemoInfo> demos) : base(demos)
    {
        Name = name;
    }

    public string Name { get; }
}
