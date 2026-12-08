---
name: .NET MAUI - Brushes
description: This sample demonstrates how to paint an area with a .NET MAUI brush.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-brushes
---

# Brushes

A .NET Multi-platform App UI (.NET MAUI) brush enables you to paint an area, such as the background of a control, using different approaches.

The `Brush` class is an abstract class that paints an area with its output. Classes that derive from `Brush` describe different ways of painting an area. The following list describes the different brush types available in .NET MAUI:

- `SolidColorBrush`, which paints an area with a solid color.
- `LinearGradientBrush`, which paints an area with a linear gradient.
- `RadialGradientBrush`, which paints an area with a radial gradient.

This sample demonstrates how to paint areas with .NET MAUI brushes, list every predefined brush, update brushes at runtime, and define gradients in CSS. Each example shows the painted area next to the properties it sets, in light and dark themes. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/brushes-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/brushes-light.png">
  <img alt="The home page, LinearGradientBrush, RadialGradientBrush, and all solid color brushes pages on iOS and Android" src="images/brushes-light.png">
</picture>

For more information about this sample, see [.NET MAUI Brushes](https://docs.microsoft.com/dotnet/maui/user-interface/brushes/).

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the brushes it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Card`, and `CodeCaption` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
