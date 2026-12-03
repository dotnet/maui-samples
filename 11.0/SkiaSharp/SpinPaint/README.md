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

This sample demonstrates how to use SkiaSharp for touch drawing in a .NET Multi-platform App UI (.NET MAUI) app. Touch the spinning disc to paint on it. Each stroke is drawn on a bitmap and mirrored into all four quarters of the disc, while the paint color cycles through the hues. Tap **Clear** to start again. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/spinpaint-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/spinpaint-light.png">
  <img alt="SpinPaint on iOS and Android" src="images/spinpaint-light.png">
</picture>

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

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes. A circular `Border` clips the canvas to the disc.
- The app uses the [Righteous](https://github.com/googlefonts/righteous) and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License). Their license files are in `Resources/Fonts`.
