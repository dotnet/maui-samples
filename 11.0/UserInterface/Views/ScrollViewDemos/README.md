---
name: .NET MAUI - ScrollView
description: This sample demonstrates how to use the .NET MAUI ScrollView.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-scrollview
---

# ScrollView

The .NET Multi-platform App UI (.NET MAUI) `ScrollView` is a view that's capable of scrolling its content. By default, `ScrollView` scrolls its content vertically. A `ScrollView` can only have a single child, although this can be other layouts.

This sample demonstrates how to use the .NET MAUI `ScrollView`.

The home page lists the demos by category. Each demo page names the layout it demonstrates: the color list pages use a `ScrollView` as the root layout, so the whole page scrolls, and the Black Cat pages put a `ScrollView` in a `Grid` row, with a live `ScrollY` readout from the `Scrolled` event and a button that calls `ScrollToAsync`. Every demo comes in a XAML and a C# version. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/home-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/home-light.png">
  <img alt="The home page, the color list, and the Black Cat demos on iOS and Android" src="images/home-light.png">
</picture>

For more information about this sample, see [.NET MAUI ScrollView](https://docs.microsoft.com/dotnet/maui/user-interface/controls/scrollview).

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the `ScrollView` it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, `ListSurface`, and `Swatch` that pages opt into. The C# pages read the same styles from the application resources.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
