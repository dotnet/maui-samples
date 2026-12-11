---
name: .NET MAUI - SkiaSharp
description: "This sample demonstrates the use of SkiaSharp in a .NET MAUI app."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: skiasharpmaui-demos
---

# .NET MAUI and SkiaSharp

SkiaSharp is a 2D graphics system for .NET and C# powered by the open-source Skia graphics engine that's used extensively in Google products. This sample shows how to use SkiaSharp in your .NET Multi-platform App UI (.NET MAUI) apps to draw 2D vector graphics, bitmaps, and text, with more than 150 demos.

![The home page, a topic page, and a demo page on iOS, and the Color Explore demo on Android, in the light theme on the left and the dark theme on the right](images/home.png)

## What's in the sample

The demos are grouped into six topics. Each topic lists its demos by the [SkiaSharp guide](https://mono.github.io/SkiaSharp/docs/guides/) article they belong to.

- **Drawing basics**: Draw circles, text, and bitmaps, integrate with .NET MAUI, work with pixels and device-independent units, animate, and use transparency.
- **Lines and paths**: Lines and stroke caps, path basics, path fill types, polylines and parametric equations, dots and dashes, and finger painting.
- **Transforms**: The translate, scale, rotate, and skew transforms, matrix transforms, touch manipulations, non-affine transforms, and 3D rotations.
- **Curves and paths**: Arcs, Bézier curves, SVG path data, clipping with paths and regions, path effects, paths and text, and path information and enumeration.
- **Bitmaps**: Display, create, crop, segment, save, and animate bitmaps, and access their pixel bits.
- **Effects**: Linear and circular gradients, bitmap tiling, noise and composition, Porter-Duff, separable, and non-separable blend modes, and mask, image, and color filters.

Every demo page is a plain `ContentPage` with an `SKCanvasView`, so its code matches the guides. `DemoPageTemplate` in `App.xaml` adds the header and the card around each demo, and `Models/DemoCatalog.cs` lists all the demos.

![Demo pages for drawing on a bitmap, a rainbow gradient, and separable blend modes on iOS, and 3D rotation on Android, in the light theme on the left and the dark theme on the right](images/demos.png)

## Use SkiaSharp in an app

To use SkiaSharp in your .NET MAUI app you should:

1. Add the `SkiaSharp.Views.Maui.Controls` NuGet package to your app. This will also install dependent SkiaSharp packages.
1. Initialize SkiaSharp in your app by calling the `UseSkiaSharp` method on the `MauiAppBuilder` object in your `MauiProgram` class:

```csharp
using SkiaSharp.Views.Maui.Controls.Hosting;

namespace MyMauiApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseSkiaSharp();

        return builder.Build();
    }
}
```

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `SkiaSharpDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build SkiaSharpDemos/SkiaSharpDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes. Canvases stay white in both themes, because most demos draw with fixed colors such as `SKColors.Black`.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The photos in `Media` are composed from [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License, see `Media/FluentEmoji-LICENSE.txt`). The brick wall, stone wall, and Newton's cradle images were drawn for this sample.

## Learn more

- [SkiaSharp guides](https://mono.github.io/SkiaSharp/docs/guides/)
- [SkiaSharp API reference](https://learn.microsoft.com/dotnet/api/skiasharp)
