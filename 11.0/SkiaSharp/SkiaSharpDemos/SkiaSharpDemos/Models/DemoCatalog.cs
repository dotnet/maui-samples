using SkiaSharpDemos.Basics;
using SkiaSharpDemos.Bitmaps;
using SkiaSharpDemos.Curves;
using SkiaSharpDemos.Effects;
using SkiaSharpDemos.Paths;
using SkiaSharpDemos.Transforms;

namespace SkiaSharpDemos.Models;

// Every demo in the app, grouped by category and by the SkiaSharp guide article it belongs to.
// The home page lists the categories, CategoryPage lists the demos, and DemoPageTemplate
// (App.xaml) shows the category and description above each demo page.
public static class DemoCatalog
{
    public static IReadOnlyList<DemoCategory> Categories { get; } =
    [
        new("Drawing basics", "Draw circles, text, and bitmaps, and animate them", MaterialIcons.Interests, "Violet",
        [
            new("Drawing a Simple Circle", MaterialIcons.Circle,
            [
                new(typeof(SimpleCirclePage), "Simple Circle", "Outline and fill a circle with SkiaSharp"),
            ]),
            new("Integrating with .NET MAUI", MaterialIcons.TouchApp,
            [
                new(typeof(TapToggleFillPage), "Tap Toggle Fill", "Tap the screen to toggle the circle fill"),
                new(typeof(ColorExplorePage), "Color Explore", "Use sliders to select color"),
            ]),
            new("Pixels and Device-Independent Units", MaterialIcons.Straighten,
            [
                new(typeof(SurfaceSizePage), "Surface Size", "Display the surface size three different ways"),
                new(typeof(EllipseFillPage), "Ellipse Fill", "Fill the surface with an ellipse"),
            ]),
            new("Basic Animation", MaterialIcons.Animation,
            [
                new(typeof(PulsatingEllipsePage), "Pulsating Ellipse", "Animate the axes of an ellipse"),
                new(typeof(ExpandingCirclesPage), "Expanding Circles", "Animate circles to expand forever"),
            ]),
            new("Integrating Text and Graphics", MaterialIcons.TextFields,
            [
                new(typeof(FramedTextPage), "Framed Text", "Draw a rounded rectangle around a text string"),
                new(typeof(OutlinedTextPage), "Outlined Text", "Outline text characters"),
            ]),
            new("Bitmap Basics", MaterialIcons.Image,
            [
                new(typeof(BasicBitmapsPage), "Basic Bitmaps", "Load and display bitmaps"),
            ]),
            new("Transparency", MaterialIcons.Opacity,
            [
                new(typeof(CodeMoreCodePage), "Code More Code", "Animate the alpha channel to fade between text strings"),
                new(typeof(BitmapDissolvePage), "Bitmap Dissolve", "Use transparency to dissolve between one bitmap and another"),
            ]),
        ]),
        new("Lines and paths", "Stroke lines and fill graphics paths", MaterialIcons.ShowChart, "Blue",
        [
            new("Lines and Stroke Caps", MaterialIcons.LineWeight,
            [
                new(typeof(StrokeCapsPage), "Stroke Caps", "List and show the three stroke cap options"),
                new(typeof(MultipleLinesPage), "Multiple Lines", "Draw multiple lines using DrawPoints"),
            ]),
            new("Path Basics", MaterialIcons.Timeline,
            [
                new(typeof(TwoTriangleContoursPage), "Two Triangle Contours", "Use a graphics path to draw open and closed triangles"),
                new(typeof(StrokeJoinsPage), "Stroke Joins", "List and show the three stroke join options"),
            ]),
            new("The Path Fill Types", MaterialIcons.Star,
            [
                new(typeof(FivePointedStarPage), "Five-Pointed Star", "Demonstrate path fill types"),
                new(typeof(OverlappingCirclesPage), "Overlapping Circles", "Draw overlapping circles"),
            ]),
            new("Polylines and Parametric Equations", MaterialIcons.Functions,
            [
                new(typeof(ArchimedeanSpiralPage), "Archimedean Spiral", "Use a graphics path to draw a spiral"),
            ]),
            new("Dots and Dashes", MaterialIcons.MoreHoriz,
            [
                new(typeof(DotsAndDashesPage), "Dots And Dashes", "Render a line with dots and dashes"),
                new(typeof(AnimatedSpiralPage), "Animated Spiral", "Animate an Archimedean Spiral"),
            ]),
            new("Finger Painting", MaterialIcons.Brush,
            [
                new(typeof(FingerPaintPage), "Finger Paint", "Draw Lines with Your Fingers"),
            ]),
        ]),
        new("Transforms", "Translate, scale, rotate, skew, and go 3D", MaterialIcons.Transform, "Teal",
        [
            new("The Translate Transform", MaterialIcons.OpenWith,
            [
                new(typeof(AccumulatedTranslatePage), "Accumulated Translate", "Discover how transforms are accumulated"),
                new(typeof(TranslateTextEffectsPage), "Translate Text Effects", "Use translation for basic text effects"),
                new(typeof(HendecagramArrayPage), "Hendecagram", "Draw 11-pointed star on the page"),
                new(typeof(HendecagramAnimationPage), "Hendecagram Animation", "Rotate the 11-pointed star in a circle"),
            ]),
            new("The Scale Transform", MaterialIcons.ZoomOutMap,
            [
                new(typeof(BasicScalePage), "Basic Scale", "Experiment with the scale transform"),
                new(typeof(CenteredScalePage), "Centered Scale", "Scale relative to a specified center point"),
                new(typeof(AnisotropicScalingPage), "Anisotropic Scaling", "Stretch a graphics object to fill the page"),
                new(typeof(AnisotropicTextPage), "Anisotropic Text", "Stretch text to fill the page"),
                new(typeof(IsotropicScalingPage), "Isotropic Scaling", "Preserve the aspect ratios when scaling"),
            ]),
            new("The Rotate Transform", MaterialIcons.RotateRight,
            [
                new(typeof(BasicRotatePage), "Basic Rotate", "Experiment with rotation"),
                new(typeof(CenteredRotatePage), "Centered Rotate", "Rotate objects around a center point"),
                new(typeof(RotatedTextPage), "Rotated Text", "Rotate a text string around a center"),
                new(typeof(RotateAndRevolvePage), "Rotate and Revolve", "Rotate a square around its center and also revolve"),
                new(typeof(UglyAnalogClockPage), "Ugly Analog Clock", "First try with an analog clock"),
            ]),
            new("The Skew Transform", MaterialIcons.FormatItalic,
            [
                new(typeof(SkewExperimentPage), "Skew Experiment", "Discover how the skew transform works"),
                new(typeof(SkewAngleExperimentPage), "Skew Angle Experiment", "Specify skew in terms of angles"),
                new(typeof(ObliqueTextPage), "Oblique Text", "Tilt text for an oblique (or italic) effect"),
                new(typeof(SkewShadowTextPage), "Shadow Text", "Use the skew transform for a text shadow"),
            ]),
            new("Matrix Transforms", MaterialIcons.GridOn,
            [
                new(typeof(PathTransformPage), "Path Transform", "Apply a transform to a path"),
                new(typeof(ShowAffineMatrixPage), "Show Affine Matrix", "Display the matrix for affine transforms"),
            ]),
            new("Touch Manipulations", MaterialIcons.PanTool,
            [
                new(typeof(TouchManipulationPage), "Touch Manipulation", "Pan, scale, and rotate a bitmap"),
                new(typeof(BitmapScatterViewPage), "Bitmap Scatter View", "Pan, scale, and rotate multiple bitmaps"),
                new(typeof(SingleFingerCornerScalePage), "Single Finger Corner Scale", "Pan and scale a bitmap with one finger"),
            ]),
            new("Non-Affine Transforms", MaterialIcons.ViewInAr,
            [
                new(typeof(TestPerspectivePage), "Test Perspective", "Experiment with the third matrix column"),
                new(typeof(TaperTransformPage), "Taper Transform", "Discover how to calculate a taper transform"),
                new(typeof(ShowNonAffineMatrixPage), "Show Non-Affine Matrix", "Display the matrix for non-affine transforms"),
            ]),
            new("3D Rotations", MaterialIcons.ThreeDRotation,
            [
                new(typeof(Rotation3DPage), "Rotation 3D", "Rotate a 2D bitmap in 3D space"),
                new(typeof(AnimatedRotation3DPage), "Animated Rotation 3D", "Animate a 2D object in 3D space"),
            ]),
        ]),
        new("Curves and paths", "Arcs, Bézier curves, clipping, and path effects", MaterialIcons.Gesture, "Pink",
        [
            new("Three Ways to Draw an Arc", MaterialIcons.PieChart,
            [
                new(typeof(AngleArcPage), "Angle Arc", "Experiment with creating an angle arc"),
                new(typeof(ExplodedPieChartPage), "Exploded Pie Chart", "Display a pie chart using the angle arc"),
                new(typeof(TangentArcPage), "Tangent Arc", "Experiment with creating a tangent arc"),
                new(typeof(RoundedHeptagonPage), "Rounded Heptagon", "Draw a heptagon with rounded corners"),
                new(typeof(EllipticalArcPage), "Elliptical Arc", "Experiment with creating an elliptical arc"),
                new(typeof(ArcInfinityPage), "Arc Infinity", "Draw an infinity sign with an elliptical arc"),
            ]),
            new("Three Types of Bézier Curves", MaterialIcons.Gesture,
            [
                new(typeof(BezierCurvePage), "Bezier Curve", "Interactively draw a cubic Bézier curve"),
                new(typeof(BezierCircularArcPage), "Bezier Circular Arc", "Draw a circular arc using a Bézier curve"),
                new(typeof(SquaringTheCirclePage), "Squaring the Circle", "Animate between a square and a circle"),
                new(typeof(BezierInfinityPage), "Bezier Infinity", "Draw an infinity sign using cubic Bézier curves"),
                new(typeof(QuadraticCurvePage), "Quadratic Curve", "Interactively draw a quadratic Bézier curve"),
                new(typeof(ConicCurvePage), "Conic Curve", "Interactively draw a conic curve"),
                new(typeof(ConicCircularArcPage), "Conic Circular Arc", "Draw a circular arc using a conic curve"),
            ]),
            new("SVG Path Data", MaterialIcons.Code,
            [
                new(typeof(PathDataHelloPage), "Path Data Hello", "Say “HELLO” using SVG path-drawing commands"),
                new(typeof(PathDataCatPage), "Path Data Cat", "Draw a cat using SVG path-drawing commands"),
                new(typeof(PrettyAnalogClockPage), "Pretty Analog Clock", "Display an analog clock using Bézier curves"),
            ]),
            new("Clipping with Paths and Regions", MaterialIcons.ContentCut,
            [
                new(typeof(MonkeyThroughKeyholePage), "Monkey through Keyhole", "Clip a bitmap to a path"),
                new(typeof(FourCircleIntersectClipPage), "Four Circle Intersect Clip", "Combine paths for a more complex clip"),
                new(typeof(ClipOperationsPage), "Clip Operations", "Illustrate the two clip operations"),
                new(typeof(RegionOperationsPage), "Region Operations", "Illustrate the six region operations"),
                new(typeof(RegionPaintPage), "Region Paint", "Paint a region to see what happens"),
                new(typeof(FourLeafCloverPage), "Four-Leaf Clover", "Draw a four-leaf clover with overlapping circles"),
            ]),
            new("Path Effects", MaterialIcons.AutoFixHigh,
            [
                new(typeof(AnimatedDottedTextPage), "Animated Dotted Text", "Animate dots around outlined text"),
                new(typeof(DotDashMorphPage), "Dot / Dash Morph", "Morph between dots and dashes"),
                new(typeof(OneDimensionalPathEffectPage), "1D Path Effect", "Explore the one-dimensional path effect"),
                new(typeof(LinkedChainPage), "Linked Chain", "Use 1D path effect to create a chain"),
                new(typeof(ConveyorBeltPage), "Conveyor Belt", "Rotate a path around another path"),
                new(typeof(HatchFillPage), "Hatch Fill", "Use 2D line effect to fill an area"),
                new(typeof(PathTileFillPage), "Path Tile Fill", "Use 2D path effect to fill an area"),
                new(typeof(AnotherRoundedHeptagonPage), "Another Rounded Heptagon", "Round corners using a path effect"),
                new(typeof(JitterExperimentPage), "Jitter Experiment", "Experiment with the discrete path effect"),
                new(typeof(JitterTextPage), "Jitter Text", "Display text with the discrete path effect"),
                new(typeof(TapToOutlineThePathPage), "Tap To Outline The Path", "Demonstrate GetFillPath"),
                new(typeof(CatsInFramePage), "Cats in Frame", "Sum two path effects"),
                new(typeof(DashedHatchLinesPage), "Dashed Hatch Lines", "Compose two path effects"),
            ]),
            new("Paths and Text", MaterialIcons.Title,
            [
                new(typeof(ClippingTextPage), "Clipping Text", "Use text to clip a bitmap"),
                new(typeof(TextPathEffectPage), "Text Path Effect", "Use text path for a 1D path effect"),
                new(typeof(CharacterOutlineOutlinesPage), "Character Outline Outlines", "Show the outline of a character outline"),
                new(typeof(CircularTextPage), "Circular Text", "Draw text along a circular path"),
            ]),
            new("Information & Enumeration", MaterialIcons.Info,
            [
                new(typeof(PathLengthPage), "Path Length", "Compute the length of a path"),
                new(typeof(UnicycleHalfPipePage), "Unicycle Half-Pipe", "Animate an object along a path"),
                new(typeof(GlobularTextPage), "Globular Text", "Transform text in 3D space"),
            ]),
        ]),
        new("Bitmaps", "Display, create, crop, save, and animate bitmaps", MaterialIcons.Image, "Orange",
        [
            new("Displaying Bitmaps", MaterialIcons.PhotoSizeSelectLarge,
            [
                new(typeof(PixelDimensionsPage), "Pixel Dimensions", "Display a bitmap in its pixel dimensions"),
                new(typeof(FillRectanglePage), "Fill Rectangle", "Display a bitmap stretched to a rectangle"),
                new(typeof(UniformScalingPage), "Uniform Scaling", "Stretch a bitmap without losing the aspect ratio"),
                new(typeof(ScalingModesPage), "Scaling Modes", "Select how a bitmap is scaled and aligned"),
                new(typeof(RectangleSubsetPage), "Rectangle Subset", "Display a rectangular subset of a bitmap"),
            ]),
            new("Bitmap Creation and Drawing", MaterialIcons.Draw,
            [
                new(typeof(HelloBitmapPage), "Hello, Bitmap!", "Create a bitmap, draw on it, and render it"),
                new(typeof(MonkeyMoustachePage), "Monkey Moustache", "Draw a moustache on a monkey"),
                new(typeof(PixelizedImagePage), "Pixelize Image", "Pixelize part of a bitmap"),
                new(typeof(BitmapRotatorPage), "Bitmap Rotator", "Rotate a bitmap by any angle"),
                new(typeof(BitmapFlipperPage), "Bitmap Flipper", "Flip a bitmap horizontally or vertically"),
            ]),
            new("Bitmap Cropping", MaterialIcons.Crop,
            [
                new(typeof(PhotoCroppingPage), "Photo Cropping", "Interactively define a bitmap cropping rectangle"),
            ]),
            new("Segmented Bitmap Rendering", MaterialIcons.GridView,
            [
                new(typeof(NinePatchDisplayPage), "Nine-Patch Display", "Scale a bitmap interior without scaling the edges"),
                new(typeof(LatticeNinePatchPage), "Lattice Nine-Patch", "Use the bitmap lattice feature to emulate nine-patch"),
                new(typeof(LatticeDisplayPage), "Lattice Display", "Experiment with the bitmap lattice display"),
            ]),
            new("Saving Bitmap Files", MaterialIcons.Save,
            [
                new(typeof(SaveFileFormatsPage), "Save File Formats", "Save a bitmap in various file formats"),
            ]),
            new("Accessing Pixel Bits", MaterialIcons.Memory,
            [
                new(typeof(GradientBitmapPage), "Gradient Bitmap", "Render a gradient by accessing the pixel bits"),
                new(typeof(RainbowSinePage), "Rainbow Sine", "Render a rainbow in the form of a sine curve"),
                new(typeof(ColorAdjustmentPage), "Color Adjustment", "Interactively adjust hue, saturation, and luminosity"),
                new(typeof(PosterizePage), "Posterize", "Reduce the color depths of an image"),
            ]),
            new("Animating Bitmaps", MaterialIcons.Movie,
            [
                new(typeof(AnimatedGifPage), "Animated Gif", "Show the animated Newton's Cradle"),
            ]),
        ]),
        new("Effects", "Gradients, tiling, blend modes, and filters", MaterialIcons.AutoFixHigh, "Rose",
        [
            new("Linear Gradients", MaterialIcons.Gradient,
            [
                new(typeof(CornerToCornerGradientPage), "Corner-to-Corner Gradient", "Render a gradient between opposite corners"),
                new(typeof(InteractiveLinearGradientPage), "Interactive Linear Gradient", "Interactively experiment with linear gradient points and modes"),
                new(typeof(GradientTextPage), "Gradient Text", "Display text with gradients based on different start and end points"),
                new(typeof(ReflectionGradientPage), "Reflection Gradient", "Use transforms and a gradient to show reflected text"),
                new(typeof(GradientAnimationPage), "Gradient Animation", "Animate a gradient around a circular axis"),
                new(typeof(RainbowGradientPage), "Rainbow Gradient", "Base a gradient on the circle of hues"),
                new(typeof(InfinityColorsPage), "Infinity Colors", "Animate a rainbow gradient across an infinity sign"),
            ]),
            new("Circular Gradients", MaterialIcons.BlurCircular,
            [
                new(typeof(RadialGradientPage), "Radial Gradient", "Demonstrate the radial gradient tile modes"),
                new(typeof(RainbowArcGradientPage), "Rainbow Arc Gradient", "Create an arc with a rainbow gradient"),
                new(typeof(RadialGradientMaskPage), "Radial Gradient Mask", "Highlight part of a bitmap with a circular gradient mask"),
                new(typeof(RadialSpecularHighlightPage), "Radial Specular Highlight", "Draw a ball with a specular highlight"),
                new(typeof(SweepGradientPage), "Sweep Gradient", "Demonstrate the sweep gradient"),
                new(typeof(ConicalGradientPage), "Conical Gradient", "Experiment with the Two-Point Conical Gradient"),
                new(typeof(ConicalSpecularHighlightPage), "Conical Specular Highlight", "Draw a ball with a specular highlight"),
            ]),
            new("Bitmap Tiling", MaterialIcons.Wallpaper,
            [
                new(typeof(BitmapTileFlipModesPage), "Bitmap Tile Flip Modes", "Demonstrate the bitmap tile modes"),
                new(typeof(AlgorithmicBrickWallPage), "Algorithmic Brick Wall", "Construct a brick wall from an algorithmically created bitmap"),
                new(typeof(ChainLinkFencePage), "Chain-Link Fence", "Construct a chain-link fence from an algorithmically created bitmap"),
                new(typeof(PhotographicBrickWallPage), "Photographic Brick Wall", "Construct a brick wall from a photograph of bricks"),
                new(typeof(StoneWallPage), "Stone Wall", "Construct a stone wall from a photograph of stones"),
                new(typeof(TileAlignmentPage), "Tile Alignment", "Demonstrate a technique to align bitmap tiles"),
                new(typeof(CenteredTilesPage), "Centered Tiles", "Center a tiled bitmap pattern within an area"),
                new(typeof(AnimatedBitmapTilePage), "Animated Bitmap Tile", "Animate a bitmap tile and a whole bitmap tile pattern"),
            ]),
            new("Noise and Composition", MaterialIcons.Grain,
            [
                new(typeof(PerlinNoisePage), "Perlin Noise", "Display fractal and turbulence Perlin noise"),
                new(typeof(TiledPerlinNoisePage), "Tiled Perlin Noise", "Display tiled Perlin noise"),
                new(typeof(ComposedPerlinNoisePage), "Composed Perlin Noise", "Display Perlin noise with a blue background"),
            ]),
            new("Porter-Duff Blend Modes", MaterialIcons.Layers,
            [
                new(typeof(PorterDuffGridPage), "Porter-Duff Grid", "See all the Porter-Duff blend modes on one screen"),
                new(typeof(BrickWallCompositingPage), "Brick Wall Compositing", "Use Porter-Duff blend modes to combine several bitmaps"),
                new(typeof(PorterDuffTransparencyPage), "Porter Duff Transparency", "See the Porter-Duff modes with transparent areas"),
                new(typeof(CompositingMaskPage), "Compositing Mask", "Highlight part of a bitmap with a circular compositing mask"),
                new(typeof(GradientTransitionsPage), "Gradient Transitions", "Transition from one bitmap to another using blend modes"),
            ]),
            new("Separable Blend Modes", MaterialIcons.InvertColors,
            [
                new(typeof(LightenAndDarkenPage), "Lighten And Darken", "See the effects of two common separable blend modes"),
                new(typeof(DodgeAndBurnPage), "Dodge And Burn", "See the effects of two other common separable blend modes"),
                new(typeof(SeparableBlendModesPage), "Separable Blend Modes", "Experiment with the separable blend modes"),
                new(typeof(PrimaryColorsPage), "Primary Colors", "Show additive and subtractive primary colors"),
            ]),
            new("Non-Separable Blend Modes", MaterialIcons.Tonality,
            [
                new(typeof(NonSeparableBlendModesPage), "Non-Separable Blend Mode", "Experiment with the non-separable blend modes"),
                new(typeof(BlueBananaPage), "Blue Banana", "Use a non-separable blend mode to alter colors"),
            ]),
            new("Mask Filters", MaterialIcons.LensBlur,
            [
                new(typeof(MaskBlurExperimentPage), "Mask Blur Experiment", "Use SKMaskFilter to blur edges of graphical objects"),
                new(typeof(BlurryReflectionPage), "Blurry Reflection", "Use a gradient and mask filter to blur reflected text"),
            ]),
            new("Image Filters", MaterialIcons.PhotoFilter,
            [
                new(typeof(ImageBlurExperimentPage), "Image Blur Experiment", "Use SKImageFilter to blur vector graphical objects and bitmaps"),
                new(typeof(DropShadowExperimentPage), "Drop Shadow Experiment", "Experiment with drop shadow parameters"),
                new(typeof(DistantLightExperimentPage), "Distant Light Experiment", "Create 3D light to engrave or emboss text"),
            ]),
            new("Color Filters", MaterialIcons.Palette,
            [
                new(typeof(GrayScaleMatrixPage), "Gray-Scale Matrix", "Use a color transform to convert colors to gray scales"),
                new(typeof(PastelMatrixPage), "Pastel Matrix", "Use a color transform to mute color intensity"),
                new(typeof(PosterizeTablePage), "Posterize Table", "Use a color table to posterize an image"),
            ]),
        ]),
    ];

    public static int DemoCount => Categories.Sum(category => category.DemoCount);

    static readonly Dictionary<Type, DemoInfo> demosByPageType =
        Categories.SelectMany(category => category.Sections)
                  .SelectMany(section => section)
                  .ToDictionary(demo => demo.PageType);

    // Finds the demo that a page type belongs to, or null for pages that aren't demos.
    public static DemoInfo? Find(Type pageType) =>
        demosByPageType.GetValueOrDefault(pageType);
}

public class DemoCategory
{
    public DemoCategory(string name, string description, string glyph, string accentKey, List<DemoSection> sections)
    {
        Name = name;
        Description = description;
        Glyph = glyph;
        Accent = Application.Current?.Resources.TryGetValue(accentKey, out var value) == true && value is Color color
            ? color
            : Colors.Gray;
        AccentBrush = new SolidColorBrush(Accent);
        Sections = sections;

        foreach (var section in sections)
        {
            section.Category = this;
            foreach (var demo in section)
            {
                demo.Category = this;
            }
        }
    }

    public string Name { get; }
    public string Description { get; }
    public string Glyph { get; }
    public Color Accent { get; }
    public Brush AccentBrush { get; }
    public List<DemoSection> Sections { get; }
    public int DemoCount => Sections.Sum(section => section.Count);
}

// A group of demos that belong to one SkiaSharp guide article.
public class DemoSection : List<DemoInfo>
{
    public DemoSection(string name, string glyph, List<DemoInfo> demos) : base(demos)
    {
        Name = name;
        Glyph = glyph;
    }

    public string Name { get; }
    public string Glyph { get; }
    public DemoCategory Category { get; internal set; } = null!;
}

public class DemoInfo
{
    public DemoInfo(Type pageType, string title, string description)
    {
        PageType = pageType;
        Title = title;
        Description = description;
    }

    public Type PageType { get; }
    public string Title { get; }
    public string Description { get; }
    public DemoCategory Category { get; internal set; } = null!;
}
