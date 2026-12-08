---
name: .NET MAUI - StackLayout
description: This sample demonstrates how to use the .NET MAUI StackLayout to organize child views in a one-dimensional stack, either horizontally or vertically.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-stacklayout
---

# StackLayout

This sample demonstrates how to use the .NET Multi-platform App UI (.NET MAUI) `StackLayout` to organize child views in a one-dimensional stack, either horizontally or vertically.

Each demo has a XAML page and an equivalent C# page, which you open from the home page: a vertical stack, a horizontal stack, child spacing, nested stacks, and alignment. Each page describes the property it demonstrates and shows the `StackLayout` in a card, in light and dark themes. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/stacklayout-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/stacklayout-light.png">
  <img alt="The home page and the vertical stack, nested stacks, and alignment pages on iOS and Android" src="images/stacklayout-light.png">
</picture>

For more information about this sample, see [.NET MAUI StackLayout](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/stacklayout).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs. The C# pages look them up with `AppResources.Color` and `AppResources.Style`.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
