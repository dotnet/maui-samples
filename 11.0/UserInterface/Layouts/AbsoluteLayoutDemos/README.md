---
name: .NET MAUI - AbsoluteLayout
description: This sample demonstrates how to use the .NET MAUI AbsoluteLayout to position and size children using explicit values.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-absolutelayout
---

# AbsoluteLayout

This sample demonstrates how to use the .NET Multi-platform App UI (.NET MAUI) `AbsoluteLayout` to position and size children using absolute values, proportional values, or both.

Each demo has a XAML page and an equivalent C# page, which you open from the home page: a header built from absolute coordinates, views pinned to the edges, a proportional chessboard, fractional coordinate conversion, a busy overlay over page content, and text that bounces across the layout. Each page describes what it demonstrates and shows the `AbsoluteLayout` in a card, in light and dark themes. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/absolutelayout-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/absolutelayout-light.png">
  <img alt="The home page and the stylish header, chessboard, and proportional position pages on iOS and Android" src="images/absolutelayout-light.png">
</picture>

For more information about this sample, see [.NET MAUI AbsoluteLayout](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/absolutelayout).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs. The C# pages look them up with `AppResources.Color` and `AppResources.Style`.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`. Inter Italic is included for the stylish header.
