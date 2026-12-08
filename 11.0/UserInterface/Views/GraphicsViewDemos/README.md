---
name: .NET MAUI - GraphicsView
description: This sample demonstrates how to use the .NET MAUI GraphicsView.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-graphicsview
---

# GraphicsView

The .NET Multi-platform App UI (.NET MAUI) `GraphicsView` is a graphics canvas on which 2D graphics can be drawn using types from the `Microsoft.Maui.Graphics` namespace.

This sample demonstrates how to use the .NET MAUI `GraphicsView`: drawing shapes, paths, images, and text, filling shapes with solid, image, pattern, and gradient paints, applying transforms, and choosing a blend mode or winding mode.

The home page groups the demos by category. Each drawing is an `IDrawable` class in the `Drawables` folder, shown on a white canvas with a short description of the API it demonstrates. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/home-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/home-light.png">
  <img alt="The home page, draw shapes, and image operations pages on iOS and Android" src="images/home-light.png">
</picture>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/demo-pages-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/demo-pages-light.png">
  <img alt="The linear gradient paint, combine transforms, blend modes, and even odd winding mode pages" src="images/demo-pages-light.png">
</picture>

For more information about this sample, see [.NET MAUI GraphicsView](https://docs.microsoft.com/dotnet/maui/user-interface/controls/graphicsview).

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the `GraphicsView` controls it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, and `Artboard` that pages opt into. `Artboard` frames each `GraphicsView` and stays white in both themes, because the drawables use fixed colors.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The image demos load `Resources/Images/dotnet_bot.png`, the .NET bots on a rocket, as an embedded resource.
