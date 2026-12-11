---
name: .NET MAUI - Mandelbrot Animation
description: "This sample demonstrates bitmap animation using SkiaSharp in a .NET MAUI app."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: skiasharpmaui-mandelbrotanimation
---

# Mandelbrot Animation

This sample demonstrates the use of SkiaSharp bitmap animations in a .NET Multi-platform App UI (.NET MAUI) app. It creates bitmaps of various zoom levels of the famous Mandelbrot Set, and then animates those bitmaps to simulate a continuous zoom.

![Mandelbrot Animation on iOS and Android, in the light theme on the left and the dark theme on the right](images/mandelbrot.png)

## What's in the sample

- **Bitmap creation**: `Mandelbrot.CalculateAsync` runs the Mandelbrot algorithm on a background thread with `Task.Run`, and reports its progress through `IProgress<double>` to a `ProgressBar`. `MainPage.xaml.cs` then colors the pixels of an `SKBitmap` directly through the pointer from `GetPixels`.
- **Local storage**: Each bitmap is encoded with `SKImage.Encode` and saved as a PNG file in local application storage, so the next run loads it with `SKBitmap.Decode` instead of creating it again.
- **Animation**: `Dispatcher.StartTimer` redraws the `SKCanvasView` about 60 times a second, and `DrawBitmap` scales a part of each bitmap to zoom in and out smoothly.
- **Delete All**: A `Button` deletes the saved bitmaps.

## How it works

Running the sample requires some patience because it first needs to create up to 50 bitmaps. After that's finished, however, the program animates those bitmaps to simulate a continuous zoom.

As the sample is creating the 50 bitmaps, it stores them in application local storage as PNG files. This allows the sample to access those PNG files the next time that you run the program, so you don't have to wait for them to be created. However, these 50 bitmaps occupy over 20 megabytes of storage on your device.

The *MainPage.xaml.cs* file begins with several constants that you can change:

- The `COUNT` constant indicates the number of bitmaps in the animation. It is initially set to 10, but you can set it to any value up to 50. Setting it to values beyond 50 adds very little, however, because at that zoom level the algorithm runs into problems caused by the resolution of double-precision floating point numbers.
- The `BITMAP_SIZE` constant indicates the square size of the bitmap. It is set to 1000 to create bitmaps of 1000-by-1000 pixels.
- The `center` field indicates the `Complex` point that the program zooms in on. There are three possible values in the sample. The point is shown below the title.

The bitmaps that the sample saves in local application storage incorporate the `center` value in their filenames. This means that if you run the sample with one `Complex` point, and then change `center` and run it again with another `Complex` point, the app's local storage will contain bitmaps for both points. The panel below the animation displays the total storage space of all the bitmaps created by the sample.

At any time while the program is running, you can tap the **Delete All** button at the bottom of the page to delete all the bitmaps. You can even do this as the sample is animating the bitmaps, because at that point, all the bitmaps have been loaded into memory. Uninstalling the program from the device also clears the app's local storage.

When you first run the program, the panel below the animation shows which bitmap is being created. The `ProgressBar` indicates the progress of the Mandelbrot algorithm. Each successive bitmap is another level of zoom - it displays 1/2 of the width and height of a square of the complex plane as the previous bitmap. Once the sample has all the bitmaps created and loaded into memory, the `Label` and `ProgressBar` show the zoom level of the bitmap being displayed, and the degree to which that bitmap is zoomed.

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
1. Open `MandelbrotAnimation.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build MandelbrotAnimation/MandelbrotAnimation.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Notes

- On some devices, the animation runs smoother if the sample is not being run under control of Visual Studio's debugger.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes.
- The app uses the [Space Mono](https://github.com/googlefonts/spacemono) and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License). Their license files are in `Resources/Fonts`.

## Learn more

- [SkiaSharp guides](https://mono.github.io/SkiaSharp/docs/guides/)
- [SkiaSharp API reference](https://learn.microsoft.com/dotnet/api/skiasharp)
