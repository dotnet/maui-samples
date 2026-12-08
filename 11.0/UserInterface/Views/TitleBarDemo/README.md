---
name: .NET MAUI - TitleBar
description: This sample demonstrates how to use the .NET MAUI TitleBar on Windows.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-titlebar
---

# TitleBar

The .NET Multi-platform App UI (.NET MAUI) `TitleBar` lets you replace a window's title bar with your own, to match the personality of your app.

This sample defines a `TitleBar` on its `Window` with a title, subtitle, and a `SearchBar`. The settings page changes the title bar at runtime: edit the title and subtitle, turn the icon and the leading, center, and trailing content on and off, switch between the standard and tall heights, hide the title bar, and set its background and foreground colors. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/titlebardemo-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/titlebardemo-light.png">
  <img alt="The title bar settings page on Mac Catalyst" src="images/titlebardemo-light.png">
</picture>

For more information about this sample, see [.NET MAUI TitleBar](https://learn.microsoft.com/dotnet/maui/user-interface/controls/titlebar).

## Notes

- `TitleBar` is only available on Mac Catalyst and Windows. The app also runs on iOS and Android, where the window has no title bar and the settings have no visible effect.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs. `Resources/Styles/TitleBarStyles.xaml` styles the views inside the title bar.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
