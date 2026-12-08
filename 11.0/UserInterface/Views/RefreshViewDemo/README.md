---
name: .NET MAUI - RefreshView
description: This sample demonstrates how to use the .NET MAUI RefreshView.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-refreshview
---

# RefreshView

The .NET Multi-platform App UI (.NET MAUI) `RefreshView` is a container control that provides pull to refresh functionality for scrollable content. Therefore, the child of a `RefreshView` must be a scrollable control, such as `ScrollView`, `CollectionView`, or `ListView`.

This sample demonstrates how to use the .NET MAUI `RefreshView`.

The page opens with a short introduction and the number of items, followed by a switch for `IsRefreshEnabled` and a `RefreshView` that wraps a `ScrollView` of colored items. Pull the items down to run the refresh `Command`, which adds 50 more colors. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/home-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/home-light.png">
  <img alt="The RefreshView page before and during a refresh on iOS and Android" src="images/home-light.png">
</picture>

For more information about this sample, see [.NET MAUI RefreshView](https://docs.microsoft.com/dotnet/maui/user-interface/controls/refreshview).

## Styling and assets

All styling lives in resource dictionaries, so the page contains little more than the `RefreshView` it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Card`, and `ListSurface` that the page opts into. The `RefreshView` sets `RefreshColor="Teal"`, which overrides the theme color of the implicit `RefreshView` style.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
