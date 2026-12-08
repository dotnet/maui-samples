using ShapesDemos.Views;

namespace ShapesDemos.Models;

// The demo pages shown on the home page, grouped by category.
public static class DemoCatalog
{
    public static IReadOnlyList<DemoCategory> Categories { get; }
    public static IReadOnlyList<DemoInfo> Demos { get; }

    static DemoCatalog()
    {
        var shapes = new DemoCategory("Shapes", AccentColor("Pink"));
        var paths = new DemoCategory("Paths and geometries", AccentColor("Violet"));
        var transforms = new DemoCategory("Transforms", AccentColor("Blue"));
        var brushes = new DemoCategory("Brushes and clipping", AccentColor("Teal"));
        var drawings = new DemoCategory("Drawings", AccentColor("Orange"));

        Categories = [shapes, paths, transforms, brushes, drawings];

        Demos =
        [
            new("Rectangle", "Fills, strokes, dashes, and rounded corners", MaterialIcons.Rectangle, typeof(RectangleDemoPage), shapes),
            new("Ellipse", "Ellipses and circles, filled and stroked", MaterialIcons.Circle, typeof(EllipseDemoPage), shapes),
            new("Line", "Strokes, dashes, and line caps", MaterialIcons.HorizontalRule, typeof(LineDemoPage), shapes),
            new("Polygon", "Closed shapes and fill rules", MaterialIcons.Pentagon, typeof(PolygonDemoPage), shapes),
            new("Polyline", "Open shapes, fill rules, and line joins", MaterialIcons.Polyline, typeof(PolylineDemoPage), shapes),

            new("Path", "Draw with path markup syntax", MaterialIcons.Gesture, typeof(PathDemoPage), paths),
            new("Path geometries", "Geometries, segments, and geometry groups", MaterialIcons.ShapeLine, typeof(PathGeometryDemoPage), paths),
            new("Path aspect", "Stretch a path with the Aspect property", MaterialIcons.AspectRatio, typeof(PathAspectDemoPage), paths),

            new("Render transforms", "Rotate, scale, skew, and translate with sliders", MaterialIcons.Tune, typeof(PathRenderTransformDemoPage), transforms),
            new("Render transform examples", "Each transform type applied to a path", MaterialIcons.Transform, typeof(PathRenderTransformExamplesDemoPage), transforms),

            new("Brushes", "Gradient fills and strokes on shapes", MaterialIcons.Gradient, typeof(BrushesDemoPage), brushes),
            new("Clipping", "Clip an image with a geometry", MaterialIcons.ContentCut, typeof(ClipDemoPage), brushes),

            new("Analog clock", "Rotate the hands with RotateTransform", MaterialIcons.Schedule, typeof(AnalogClockDemoPage), drawings),
            new("Baby elephant", "A drawing made of filled paths", MaterialIcons.EmojiNature, typeof(BabyElephantDemoPage), drawings),
            new("Cat", "Lines and arcs in one PathGeometry", MaterialIcons.Pets, typeof(CatDemoPage), drawings),
            new("Clip art man", "A drawing made of polygons", MaterialIcons.Person, typeof(ClipArtManDemoPage), drawings),
            new("Flower", "Rotated copies of one styled petal", MaterialIcons.LocalFlorist, typeof(FlowerDemoPage), drawings),
            new("Hello", "Letters drawn with path markup", MaterialIcons.TextFields, typeof(HelloDemoPage), drawings),
            new("Monkey face", "Layered paths converted from SVG", MaterialIcons.Face, typeof(MonkeyFaceDemoPage), drawings),
            new("Spiral", "A Polyline built in code", MaterialIcons.Cyclone, typeof(SpiralDemoPage), drawings),
            new("Moving spiral", "Animate StrokeDashOffset with a timer", MaterialIcons.Animation, typeof(SpiralRunnerDemoPage), drawings),
            new("Inverted Xamagon", "A white path on a filled rectangle", MaterialIcons.Hexagon, typeof(InvertedXamagonDemoPage), drawings),
        ];
    }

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
        Accent = accent;
        AccentBrush = new SolidColorBrush(accent);
    }

    public string Name { get; }
    public Color Accent { get; }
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

public class DemoGroup : List<DemoInfo>
{
    public DemoGroup(DemoCategory category, IEnumerable<DemoInfo> demos) : base(demos)
    {
        Category = category;
    }

    public DemoCategory Category { get; }
    public string Name => Category.Name;
}
