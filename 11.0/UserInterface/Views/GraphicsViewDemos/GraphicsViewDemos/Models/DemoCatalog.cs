using GraphicsViewDemos.Views;

namespace GraphicsViewDemos.Models;

// The demo pages shown on the home page, grouped by category.
public static class DemoCatalog
{
    public static IReadOnlyList<DemoGroup> Groups { get; }

    static DemoCatalog()
    {
        var drawing = new DemoCategory("Drawing", AccentColor("Pink"));
        var paint = new DemoCategory("Paint", AccentColor("Orange"));
        var transforms = new DemoCategory("Transforms", AccentColor("Blue"));
        var windingModes = new DemoCategory("Winding modes", AccentColor("Teal"));

        Groups =
        [
            new(drawing,
            [
                new("Draw shapes", "Lines, shapes, paths, text, shadows, and clipping", MaterialIcons.Interests, typeof(DrawShapesPage), drawing),
                new("Image operations", "Load, resize, downsize, and save images", MaterialIcons.Image, typeof(ImagesPage), drawing),
                new("Blend modes", "Combine overlapping colors with BlendMode", MaterialIcons.JoinInner, typeof(BlendModesPage), drawing),
            ]),
            new(paint,
            [
                new("Solid paint", "Fill a shape with a single color", MaterialIcons.FormatColorFill, typeof(SolidPaintPage), paint),
                new("Image paint", "Fill a shape with a repeating image", MaterialIcons.Wallpaper, typeof(ImagePaintPage), paint),
                new("Pattern paint", "Fill a shape with a repeating drawing", MaterialIcons.Pattern, typeof(PatternPaintPage), paint),
                new("Linear gradient paint", "Blend colors along a line", MaterialIcons.Gradient, typeof(LinearGradientPaintPage), paint),
                new("Radial gradient paint", "Blend colors outward from a center", MaterialIcons.BlurOn, typeof(RadialGradientPaintPage), paint),
            ]),
            new(transforms,
            [
                new("Translate", "Move the origin with Translate", MaterialIcons.OpenWith, typeof(TranslateTransformPage), transforms),
                new("Scale", "Make drawings bigger or smaller with Scale", MaterialIcons.OpenInFull, typeof(ScaleTransformPage), transforms),
                new("Rotate", "Turn drawings around a point with Rotate", MaterialIcons.RotateRight, typeof(RotateTransformPage), transforms),
                new("Combine transforms", "Draw a clock with Translate, Scale, and Rotate", MaterialIcons.Schedule, typeof(CombineTransformsPage), transforms),
                new("Affine", "Apply any Matrix3x2 with ConcatenateTransform", MaterialIcons.Transform, typeof(AffineTransformPage), transforms),
            ]),
            new(windingModes,
            [
                new("Non zero", "Fill areas with a nonzero winding count", MaterialIcons.Star, typeof(NonZeroWindingModePage), windingModes),
                new("Even odd", "Leave areas enclosed an even number of times empty", MaterialIcons.StarBorder, typeof(EvenOddWindingModePage), windingModes),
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
    public DemoGroup(DemoCategory category, IReadOnlyList<DemoInfo> demos)
    {
        Category = category;
        Demos = demos;
    }

    public DemoCategory Category { get; }
    public IReadOnlyList<DemoInfo> Demos { get; }
}
