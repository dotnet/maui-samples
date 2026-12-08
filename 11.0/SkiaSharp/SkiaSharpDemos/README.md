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

SkiaSharp is a 2D graphics system for .NET and C# powered by the open-source Skia graphics engine that's used extensively in Google products. You can use SkiaSharp in your .NET Multi-platform App UI (.NET MAUI) apps to draw 2D vector graphics, bitmaps, and text.

This sample contains more than 150 SkiaSharp demos, grouped into six topics: drawing basics, lines and paths, transforms, curves and paths, bitmaps, and effects. Each topic lists its demos by the [SkiaSharp guide](https://mono.github.io/SkiaSharp/docs/guides/) article they belong to. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/home-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/home-light.png">
  <img alt="The home page, a topic page, and a demo page on iOS, and the Color Explore demo on Android" src="images/home-light.png">
</picture>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/demos-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/demos-light.png">
  <img alt="Demo pages for drawing on a bitmap, a rainbow gradient, and separable blend modes on iOS, and 3D rotation on Android" src="images/demos-light.png">
</picture>

Every demo page is a plain `ContentPage` with an `SKCanvasView`, so its code matches the guides. `DemoPageTemplate` in `App.xaml` adds the header and the card around each demo, and `Models/DemoCatalog.cs` lists all the demos.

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

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes. Canvases stay white in both themes, because most demos draw with fixed colors such as `SKColors.Black`.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The photos in `Media` are composed from [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License, see `Media/FluentEmoji-LICENSE.txt`). The brick wall, stone wall, and Newton's cradle images were drawn for this sample.
