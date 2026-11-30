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

This sample shows how to animate any view in .NET Multi-platform App UI (.NET MAUI). Fade, rotate, scale, and move views with the built-in `FadeToAsync`, `RotateToAsync`, `ScaleToAsync`, and `TranslateToAsync` extension methods, and build your own `ColorTo` animation with `Animate`.

The easings page shows every built-in and custom easing curve: tap a curve to play it, or double-tap it to try it in an editor that commits an `Animation` with child animations. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/animations-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/animations-light.png">
  <img alt="The home page and demo pages on iOS and Android" src="images/animations-light.png">
</picture>

For more information about this sample, see [Basic animation](https://learn.microsoft.com/dotnet/maui/user-interface/animation/basic), [Easing functions](https://learn.microsoft.com/dotnet/maui/user-interface/animation/easing), and [Custom animation](https://learn.microsoft.com/dotnet/maui/user-interface/animation/custom).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs. `Resources/Styles/AnimationStyles.xaml` holds the easing card template and curve gradients.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The ghost, balloon, and flying saucer are [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License). The license file is in `Resources/Images/Emoji`.
