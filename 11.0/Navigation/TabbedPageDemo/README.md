---
name: .NET MAUI - TabbedPage with ItemsSource
description: "How to create the pages of a TabbedPage from a collection, with ItemsSource and ItemTemplate (navigation)"
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-tabbedpagedemo
---
# TabbedPage

This sample demonstrates how to use a `TabbedPage` to navigate through a collection of pages. The `TabbedPage` is constructed by assigning a collection to the `ItemsSource` property and assigning a `DataTemplate` to the `ItemTemplate` property to return pages for objects in the collection.

The app sets the `ItemsSource` of a `TabbedPage` to three monkeys, and its `ItemTemplate` creates a `ContentPage` for each one, with the monkey's name as the tab title. Each page shows the monkey's picture and its taxonomy. The Subfamily and Tribe rows are hidden for monkeys that don't have them. `TabbedPageDemoPageCS` builds the same page in C#.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/tabbedpagedemo-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/tabbedpagedemo-light.png">
  <img alt="The Chimpanzee, Orangutan, and Tamarin tabs of the TabbedPage, each with a monkey picture and its taxonomy, on iOS and Android" src="images/tabbedpagedemo-light.png">
</picture>

For more information about the sample see [Tabbed Page](https://learn.microsoft.com/dotnet/maui/user-interface/pages/tabbedpage).

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control and the navigation chrome, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The monkey pictures are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Monkeys` with their license file, so the sample works offline.
