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

This .NET Multi-platform App UI (.NET MAUI) sample shows how to paint an area, such as the background of a control, with a brush. You learn how to use the classes that derive from the abstract `Brush` class, list every predefined brush, update brushes at runtime, and define gradients in CSS.

![The home page, LinearGradientBrush, RadialGradientBrush, and all solid color brushes pages on iOS and Android, in the light theme on the left and the dark theme on the right](images/brushes.png)

## What's in the sample

Classes that derive from `Brush` describe different ways of painting an area. Each demo page shows the painted area next to the properties it sets, in light and dark themes. The home page groups the demos into brush types and techniques:

- **SolidColorBrush**: A `SolidColorBrush`, which paints an area with a solid color, set from a predefined brush such as `Brush.Indigo`, a named color, a hexadecimal value, or property element syntax.
- **All solid color brushes**: Every predefined `SolidColorBrush` on the `Brush` class, read with reflection.
- **LinearGradientBrush**: A `LinearGradientBrush`, which paints an area with a linear gradient, with horizontal, vertical, and diagonal `StartPoint` and `EndPoint` values and four `GradientStops`.
- **RadialGradientBrush**: A `RadialGradientBrush`, which paints an area with a radial gradient, with different `Center` and `Radius` values.
- **Update brushes at runtime**: A timer that assigns new brushes with random colors to each `Border`'s `Background` every second.
- **CSS gradients**: The `linear-gradient()` and `radial-gradient()` CSS functions in a page's `StyleSheet`, applied with `StyleClass`.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `BrushesDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build BrushesDemos/BrushesDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the brushes it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Card`, and `CodeCaption` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [.NET MAUI Brushes](https://learn.microsoft.com/dotnet/maui/user-interface/brushes/)
- [Style apps using Cascading Style Sheets (CSS)](https://learn.microsoft.com/dotnet/maui/user-interface/styles/css)
