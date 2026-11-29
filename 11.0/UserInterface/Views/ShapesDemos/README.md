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

A .NET Multi-platform App UI (.NET MAUI) `Shape` is a type of `View` that enables you to draw a shape to the screen. `Shape` objects can be used inside layout classes and most controls, because the `Shape` class derives from the `View` class.

This sample demonstrates how to use .NET MAUI Shapes: `Rectangle`, `Ellipse`, `Line`, `Polygon`, `Polyline`, and `Path`, with geometries, fill rules, transforms, brushes, and clipping, plus a few complete drawings.

The home page groups the demos by category, and you can search or filter them. Each demo page names the API it uses, then draws each example on a light canvas, so the shapes keep their colors in both light and dark themes. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/home-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/home-light.png">
  <img alt="The home page, Rectangle, Path aspect, and Analog clock pages on iOS and Android" src="images/home-light.png">
</picture>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/demo-pages-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/demo-pages-light.png">
  <img alt="The Polyline, Render transforms, Clipping, and Flower pages" src="images/demo-pages-light.png">
</picture>

For more information about the sample, see [.NET MAUI Shapes](https://docs.microsoft.com/dotnet/maui/user-interface/controls/shapes/).

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the shapes it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `ExampleTitle`, and `Artboard` that pages opt into.
- `Controls/ScaleToFitView.cs` scales the drawings on the Drawings pages to fit the screen, without changing their coordinates.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
