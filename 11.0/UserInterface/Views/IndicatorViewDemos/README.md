---
name: .NET MAUI - IndicatorView
description: This sample demonstrates how to use the .NET MAUI IndicatorView.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-indicatorview
---

# IndicatorView

The .NET Multi-platform App UI (.NET MAUI) `IndicatorView` is a control that displays indicators that represent the number of items, and current position, in a `CarouselView`.

This sample demonstrates how to use the .NET MAUI `IndicatorView`.

The home page lists the demos by category. Each demo page names the API it uses, then shows a `CarouselView` of monkeys with its `IndicatorView`: plain indicators, indicators drawn by a template with a `Selected` visual state, and indicators you configure with pickers. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/home-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/home-light.png">
  <img alt="The home page and the basic, templated, and configurable IndicatorView demos on iOS and Android" src="images/home-light.png">
</picture>

For more information about this sample, see [.NET MAUI IndicatorView](https://docs.microsoft.com/dotnet/maui/user-interface/controls/indicatorview).

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the `CarouselView` and `IndicatorView` it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, `DemoSurface`, and `ItemCard` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). The templated indicators use a glyph from [Ionicons](https://github.com/ionic-team/ionicons) 2 (MIT License). Their license files are in `Resources/Fonts`.
- The monkey images are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Animals` with their license file, so the sample works offline.
