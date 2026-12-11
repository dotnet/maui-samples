---
name: .NET MAUI - Shapes
description: This sample demonstrates how to use .NET MAUI Shapes, to draw different shapes.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-shapes
---

# Shapes

A .NET Multi-platform App UI (.NET MAUI) `Shape` is a type of `View` that draws a shape to the screen. Because `Shape` derives from `View`, you can use shapes inside layouts and most controls. This sample shows `Rectangle`, `Ellipse`, `Line`, `Polygon`, `Polyline`, and `Path`, with geometries, fill rules, transforms, brushes, and clipping, plus a few complete drawings.

![The home page, Rectangle, Path aspect, and Analog clock pages on iOS and Android, in the light theme on the left and the dark theme on the right](images/home.png)

## What's in the sample

The home page groups the demos by category, and you can search or filter them. Each demo page names the API it uses, then draws each example on a light canvas, so the shapes keep their colors in both light and dark themes.

- **Shapes**: `Rectangle` fills, strokes, dashes, and rounded corners; filled and stroked `Ellipse` shapes and circles; `Line` strokes, dashes, and line caps; closed `Polygon` shapes and fill rules; and open `Polyline` shapes, fill rules, and line joins.
- **Paths and geometries**: A `Path` drawn with path markup syntax, geometries, segments, and geometry groups, and stretching a path with the `Aspect` property.
- **Transforms**: Rotate, scale, skew, and translate a path with sliders, and examples of each render transform type.
- **Brushes and clipping**: Gradient fills and strokes on shapes, and an image clipped with a geometry.
- **Drawings**: An analog clock whose hands turn with `RotateTransform`, a baby elephant made of filled paths, a cat of lines and arcs in one `PathGeometry`, a clip art man made of polygons, a flower of rotated petals, "Hello" in path markup, a monkey face converted from SVG, a spiral `Polyline` built in code, a moving spiral that animates `StrokeDashOffset` with a timer, and an inverted Xamagon.

![The Polyline, Render transforms, Clipping, and Flower pages, in the light theme on the left and the dark theme on the right](images/demo-pages.png)

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `ShapesDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build ShapesDemos/ShapesDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the shapes it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `ExampleTitle`, and `Artboard` that pages opt into.
- `Controls/ScaleToFitView.cs` scales the drawings on the Drawings pages to fit the screen, without changing their coordinates.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [Shapes](https://learn.microsoft.com/dotnet/maui/user-interface/controls/shapes/)
