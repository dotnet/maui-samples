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

The .NET Multi-platform App UI (.NET MAUI) `IndicatorView` displays indicators that represent the number of items, and the current position, in a `CarouselView`. This sample shows how to connect an `IndicatorView` to a `CarouselView` and customize its indicators.

![The home page and the basic, templated, and configurable IndicatorView demos on iOS and Android, in the light theme on the left and the dark theme on the right](images/home.png)

## What's in the sample

The home page lists the demos by category. Each demo page names the API it uses, then shows a `CarouselView` of monkeys with its `IndicatorView`.

- **Basic IndicatorView**: `CarouselView.IndicatorView` links the carousel to the indicators, with one indicator per monkey. Swipe the cards and the selected indicator follows.
- **Templated IndicatorView**: `IndicatorTemplate` draws each indicator as a `Label` with a font icon, and the `Selected` visual state colors the icon for the current card.
- **Configurable IndicatorView**: Pickers set `IndicatorColor`, `SelectedIndicatorColor`, `IndicatorsShape`, `MaximumVisible`, and `IndicatorSize`.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `IndicatorViewDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build IndicatorViewDemos/IndicatorViewDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the `CarouselView` and `IndicatorView` it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, `DemoSurface`, and `ItemCard` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). The templated indicators use a glyph from [Ionicons](https://github.com/ionic-team/ionicons) 2 (MIT License). Their license files are in `Resources/Fonts`.
- The monkey images are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Animals` with their license file, so the sample works offline.

## Learn more

- [IndicatorView](https://learn.microsoft.com/dotnet/maui/user-interface/controls/indicatorview)
- [CarouselView](https://learn.microsoft.com/dotnet/maui/user-interface/controls/carouselview/)
