---
name: .NET MAUI - TabbedPageSVGIcons
description: "Tabbed page navigation with SVG icons for tab items"
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-TabbedPageSVGIcons
---
# TabbedPageSVGIcons

This sample demonstrates Tabbed page navigation with SVG icons for tab items in .NET MAUI applications.

Each tab's icon is an SVG file in `Resources/Images`: `apple.svg`, `android.svg`, and `windows.svg`. .NET MAUI converts SVG images to PNG files at build time, so the pages set `IconImageSource` to `apple.png`, `android.png`, and `windows.png`. Each tab page names its icon files and shows the icon large. The tab bar tints the icons with the selected and unselected tab colors.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/tabbedpagesvgicons-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/tabbedpagesvgicons-light.png">
  <img alt="A tab of the TabbedPage with SVG icons, showing the icon file names, a large preview of the icon, and the tab bar with the Apple, Android, and Windows icons, on iOS and Android" src="images/tabbedpagesvgicons-light.png">
</picture>

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control and the navigation chrome, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The tab icons, `apple.svg`, `android.svg`, and `windows.svg`, are in `Resources/Images`.
