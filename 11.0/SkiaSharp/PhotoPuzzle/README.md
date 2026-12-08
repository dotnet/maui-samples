---
name: .NET MAUI - Photo Puzzle
description: "Photo Puzzle is a variation of the classic 14-15 puzzle, written using .NET MAUI and SkiaSharp."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: skiasharpmaui-photopuzzle
---

# Photo Puzzle

This sample demonstrates the use of SkiaSharp in a .NET Multi-platform App UI (.NET MAUI) app. It's a variation of the classic 15 puzzle that cuts a photo of your choice into 15 tiles.

![Picking and cropping a photo on iOS, and playing the shuffled puzzle on Android, in the light theme on the left and the dark theme on the right](images/photopuzzle.png)

## How to play

On the early Mac, the 15 puzzle was called PUZZLE. In early Windows, it was the only sample for Microsoft Pascal for Windows 1.0, where it was called MUZZLE (for "Microsoft Puzzle"). This is the .NET MAUI version.

Pick a photo from your library, or use the sample picture that comes with the app. Rotate it if necessary, and crop it to a square. The app then cuts it into 15 tiles.

After pressing the **Randomize** button, just tap a tile to move it into an empty position. You can *tap* any tile in the row or column of the empty position to move one, two, or three tiles at once. Use the numbers in the lower-right corner of each tile as a guide. The app counts your moves and tells you when the picture is back together.

## What's in the sample

- **Pick a photo**: `PickPhotoPage` picks a photo with `MediaPicker.Default.PickPhotosAsync`, or loads the sample picture from an embedded resource, and decodes it into an `SKBitmap`.
- **Rotate**: `RotatePhotoPage` rotates the bitmap by 90 degrees with `SKCanvas.RotateDegrees`.
- **Crop**: `PhotoCropperCanvasView` derives from `SKCanvasView` and uses its `Touch` event to drag the corners of a square cropping rectangle.
- **Puzzle**: `CropPhotoPage` cuts the cropped bitmap into 15 tiles with `DrawBitmap`, and turns each one into an `SKBitmapImageSource`. `PhotoPuzzlePage` slides the tiles with `TranslateToAsync`.
- **Navigation**: The pages are pushed onto a `NavigationPage`, and a `StepBar` control shows each step.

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
1. Open `PhotoPuzzle.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build PhotoPuzzle/PhotoPuzzle.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes.
- The app uses the [Lilita One](https://fonts.google.com/specimen/Lilita+One) and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License). Their license files are in `Resources/Fonts`.
- The puzzle piece and the sample picture are made from [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License, see `Media/FluentEmoji-LICENSE.txt`).

## Learn more

- [SkiaSharp guides](https://mono.github.io/SkiaSharp/docs/guides/)
- [SkiaSharp API reference](https://learn.microsoft.com/dotnet/api/skiasharp)
- [Media picker for photos and videos](https://learn.microsoft.com/dotnet/maui/platform-integration/device-media/picker)
