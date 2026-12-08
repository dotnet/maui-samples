---
name: .NET MAUI - Shell Tabs
description: "This sample demonstrates how to use Shell with tabs and navigate between its pages of information (navigation)."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-shelltabs
---
# Shell Tabs

This sample demonstrates how to use `Shell` with tabs and navigate between its pages of information.

The app's `AppShell` has a `TabBar` with four `Tab` objects, and each `Tab` has a `ShellContent` that creates `MainPage` from its `ContentTemplate` when you first open the tab. The tab icons are single-color SVG images, so the tab bar tints them to show the selected tab. Each page shows which tab it's on, its route, the Shell hierarchy behind it, and a counter that each tab keeps separately.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/shelltabbarsample-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/shelltabbarsample-light.png">
  <img alt="A tab of the Shell tabs sample, showing the selected tab, its route, the Shell hierarchy, and the tab bar, on iOS and Android" src="images/shelltabbarsample-light.png">
</picture>

For more information about the sample see [Shell Tabs](https://docs.microsoft.com/en-us/dotnet/maui/fundamentals/shell/tabs).

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control and the navigation chrome, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The tab icons, `tab_one.svg` to `tab_four.svg` in `Resources/Images`, are the `looks_one` to `looks_4` icons of Material Icons Round. .NET MAUI converts them to PNG at build time, and `App.xaml` references them as `FileImageSource` resources.
