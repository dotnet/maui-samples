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

The .NET Multi-platform App UI (.NET MAUI) `GraphicsView` is a canvas on which you draw 2D graphics with types from the `Microsoft.Maui.Graphics` namespace. This sample shows how to draw shapes, paths, images, and text, fill shapes with different paints, apply transforms, and choose a blend mode or winding mode.

![The home page, draw shapes, and image operations pages on iOS and Android, in the light theme on the left and the dark theme on the right](images/home.png)

## What's in the sample

The home page groups the demos by category. Each drawing is an `IDrawable` class in the `Drawables` folder, shown on a white canvas with a short description of the API it demonstrates.

- **Drawing**: Lines, shapes, paths, text, shadows, and clipping; loading, resizing, downsizing, and saving images; and combining overlapping colors with `BlendMode`.
- **Paint**: Fill shapes with a solid color, a repeating image, a repeating pattern, and linear and radial gradients.
- **Transforms**: `Translate`, `Scale`, and `Rotate`, a clock drawn by combining them, and an affine transform that applies any `Matrix3x2` with `ConcatenateTransform`.
- **Winding modes**: Fill a path with the nonzero and even-odd winding modes.

![The linear gradient paint, combine transforms, blend modes, and even odd winding mode pages, in the light theme on the left and the dark theme on the right](images/demo-pages.png)

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `GraphicsViewDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build GraphicsViewDemos/GraphicsViewDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the `GraphicsView` controls it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, and `Artboard` that pages opt into. `Artboard` frames each `GraphicsView` and stays white in both themes, because the drawables use fixed colors.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The image demos load `Resources/Images/dotnet_bot.png`, the .NET bots on a rocket, as an embedded resource.

## Learn more

- [GraphicsView](https://learn.microsoft.com/dotnet/maui/user-interface/controls/graphicsview)
- [Graphics](https://learn.microsoft.com/dotnet/maui/user-interface/graphics/)
