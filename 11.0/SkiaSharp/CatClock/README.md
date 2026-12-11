---
name: .NET MAUI - Cat Clock
description: "This sample demonstrates various features of SkiaSharp graphics in a .NET MAUI app."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: skiasharpmaui-catclock
---

# Cat Clock

This sample demonstrates various features of SkiaSharp graphics in a .NET Multi-platform App UI (.NET MAUI) app. It draws a cat-shaped wall clock with a swinging tail in an `SKCanvasView`.

![Cat Clock on iOS and Android, in the light theme on the left and the dark theme on the right](images/catclock.png)

## What's in the sample

- **Cat**: `SKPath` objects built with `MoveTo`, `LineTo`, `ArcTo`, and `CubicTo` draw the ears, eyes, and tail. `SKCanvas.Scale` mirrors the ears, eyes, and whiskers to the other side of the face.
- **Clock hands**: `SKPath.ParseSvgPathData` creates the hour and minute hands from SVG path data, and `RotateDegrees` turns them, and the second hand, to the current time.
- **Wood grain**: An `SKShader` from `SKShader.CreateBitmap` with `SKShaderTileMode.Mirror` fills the background with the embedded `Media/woodgrain.png` bitmap.
- **Animation**: `Dispatcher.StartTimer` calls `InvalidateSurface` 60 times a second, and the tail's control points swing with the seconds.
- **Time label**: A `Label` above the clock shows the day and time, for screen readers and at a glance.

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
1. Open `CatClock.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build CatClock/CatClock.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes.
- The app uses the [Pacifico](https://github.com/googlefonts/Pacifico) and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License). Their license files are in `Resources/Fonts`.
- The wood grain in `Media/woodgrain.png` was drawn for this sample.

## Learn more

- [SkiaSharp guides](https://mono.github.io/SkiaSharp/docs/guides/)
- [SkiaSharp API reference](https://learn.microsoft.com/dotnet/api/skiasharp)
