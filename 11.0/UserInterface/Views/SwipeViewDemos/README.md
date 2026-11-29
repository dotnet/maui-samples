---
name: .NET MAUI - SwipeView
description: This sample demonstrates how to use the .NET MAUI SwipeView.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-swipeview
---

# SwipeView

The .NET Multi-platform App UI (.NET MAUI) `SwipeView` is a container control that wraps around an item of content, and provides context menu items that are revealed by a swipe gesture.

This sample demonstrates how to use the .NET MAUI `SwipeView`.

The home page lists the demos by category: swipe items, swipe behavior, and events and methods. Each demo page names the API it uses, then shows one or more swipe-enabled items in a card, with a hint that tells you which way to swipe. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/home-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/home-light.png">
  <img alt="The home page and the swipe direction, icon and text colors, and swipe events demos on iOS and Android" src="images/home-light.png">
</picture>

For more information about this sample, see [.NET MAUI SwipeView](https://docs.microsoft.com/dotnet/maui/user-interface/controls/swipeview).

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the `SwipeView` it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into. `SwipeRow` rounds the corners of a `SwipeView` and its swipe items, and `SwipeContent` gives the swipe content an opaque, theme-aware background.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`. The `favorite`, `delete`, and `share` swipe item icons are Material Icons Round glyphs saved as SVG files, which .NET MAUI converts to the PNG files that the pages reference.

## Swiping right on iOS

From iOS 26, a swipe to the right that starts anywhere on a pushed page navigates back, which stops a `SwipeView` from revealing its `LeftItems`. `MainPage` turns that gesture off when it loads, so every demo works with a swipe. The back button still navigates back.
