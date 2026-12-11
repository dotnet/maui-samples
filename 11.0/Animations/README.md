---
name: .NET MAUI - Animations
description: "This sample demonstrates various animations you can do in .NET MAUI."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: animations
---

# Animations

This sample shows how to animate any view in .NET Multi-platform App UI (.NET MAUI). Fade, rotate, scale, and move views with the built-in `FadeToAsync`, `RotateToAsync`, `ScaleToAsync`, and `TranslateToAsync` extension methods, cancel them with a `CancellationToken`, and build your own `ColorTo` animation with `Animate`.

![The home page and demo pages on iOS, in the light theme on the left and the dark theme on the right](images/animations.png)

## What's in the sample

- **Fade**: `FadeToAsync` animates an image's `Opacity` out and back in.
- **Cancel**: Passing a `CancellationToken` to `FadeToAsync` stops the fade early. The returned `Task<bool>` is `true` when the animation was canceled and `false` when it completed.
- **Rotate**: `RotateToAsync` and `TranslateToAsync` run together with `Easing.CubicInOut`.
- **Scale**: `ScaleToAsync` shrinks and grows an image with `Easing.SpringIn` and `Easing.SpringOut`.
- **Translate**: `TranslateToAsync` and `ScaleToAsync` move and shrink an image at the same time.
- **Custom animation**: A `ColorTo` extension method, built on `Animate`, animates the page's background color.
- **Easings**: Cards for every built-in and custom `Easing` curve. Tap a curve to play it, or double-tap it to try it in an editor that commits an `Animation` with child animations.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `Animations.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build Animations/Animations.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs. `Resources/Styles/AnimationStyles.xaml` holds the easing card template and curve gradients.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The ghost, balloon, and flying saucer are [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License). The license file is in `Resources/Images/Emoji`.

## Learn more

- [Basic animation](https://learn.microsoft.com/dotnet/maui/user-interface/animation/basic)
- [Easing functions](https://learn.microsoft.com/dotnet/maui/user-interface/animation/easing)
- [Custom animation](https://learn.microsoft.com/dotnet/maui/user-interface/animation/custom)
