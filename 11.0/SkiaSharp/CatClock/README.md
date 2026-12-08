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

This sample demonstrates various features of SkiaSharp graphics in a .NET Multi-platform App UI (.NET MAUI) app. It draws a cat-shaped wall clock with a swinging tail. The cat, its eyes, and the clock hands are SkiaSharp paths, drawn 60 times a second on a wood-grain background that comes from a mirrored bitmap shader. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/catclock-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/catclock-light.png">
  <img alt="Cat Clock on iOS and Android" src="images/catclock-light.png">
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

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes.
- The app uses the [Pacifico](https://github.com/googlefonts/Pacifico) and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License). Their license files are in `Resources/Fonts`.
- The wood grain in `Media/woodgrain.png` was drawn for this sample.
