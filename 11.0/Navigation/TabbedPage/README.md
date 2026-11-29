---
name: .NET MAUI - TabbedPage
description: "How to use a TabbedPage to navigate through a collection of pages (navigation)"
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-tabbedpage
---
# TabbedPage

This sample demonstrates how to use a `TabbedPage` to navigate through a collection of pages. The `TabbedPage` is constructed by assigning a collection to the `ItemsSource` property and assigning a `DataTemplate` to the `ItemTemplate` property to return pages for objects in the collection.

The app's root page, `AppTabbedPage`, has four tabs. Each tab is a `NavigationPage` that hosts its own `MainPage`, and the tab icons are Material Icons glyphs set as `FontImageSource` resources. On Android, the tabs move to the bottom of the screen with the `ToolbarPlacement` platform-specific. Each page shows which tab it's on, the page hierarchy behind it, and a counter that each tab keeps separately.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/tabbedpage-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/tabbedpage-light.png">
  <img alt="A tab of the TabbedPage sample, showing the selected tab, its page hierarchy, and the tab bar, on iOS and Android" src="images/tabbedpage-light.png">
</picture>

For more information about the sample see [Tabbed Page](https://docs.microsoft.com/dotnet/maui/user-interface/pages/tabbedpage).

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control and the navigation chrome, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The tab icons are the `looks_one` to `looks_4` glyphs of Material Icons Round, defined as `FontImageSource` resources in `App.xaml`.
