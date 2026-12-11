---
name: .NET MAUI - SpinPaint
description: "SpinPaint is a .NET MAUI sample that simulates a revolving disk that you can paint on by touching and moving your fingers."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: skiasharpmaui-spinpaint
---

# SpinPaint

This sample demonstrates how to use SkiaSharp for touch drawing in a .NET Multi-platform App UI (.NET MAUI) app. Touch the spinning disc to paint on it, and tap **Clear** to start again.

![SpinPaint on iOS and Android, in the light theme on the left and the dark theme on the right](images/spinpaint.png)

## What's in the sample

- **Touch**: The `SKCanvasView` sets `EnableTouchEvents` and handles its `Touch` event, tracking each finger by its ID so that you can paint with several fingers at once.
- **Spinning disc**: A `Dispatcher.StartTimer` loop rotates the disc once every five seconds. `SKMatrix.CreateRotationDegrees` maps each touch point onto the rotating bitmap.
- **Mirrored strokes**: Each stroke is drawn on an `SKBitmap` and mirrored into all four quarters of the disc.
- **Color**: `SKColor.FromHsl` cycles the paint color through the hues, and the title takes the same color.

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
1. Open `SpinPaint.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build SpinPaint/SpinPaint.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes. A circular `Border` clips the canvas to the disc.
- The app uses the [Righteous](https://fonts.google.com/specimen/Righteous) and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License). Their license files are in `Resources/Fonts`.

## Learn more

- [SkiaSharp guides](https://mono.github.io/SkiaSharp/docs/guides/)
- [SkiaSharp API reference](https://learn.microsoft.com/dotnet/api/skiasharp)
