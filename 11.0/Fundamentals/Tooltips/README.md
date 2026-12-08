---
name: .NET MAUI - Tooltips
description: This sample demonstrates creating tooltips that display on hover.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: fundamentals-tooltips
---

# Tooltips

This sample shows how to add tooltips to .NET Multi-platform App UI (.NET MAUI) views by setting the `ToolTipProperties.Text` attached property. An image, two labels, and a button each have a tooltip, and the text of each one is shown beneath it. Hover over a view on Windows or Mac Catalyst, or long-press it on Android, to see its tooltip. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/tooltips-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/tooltips-light.png">
  <img alt="The tooltips page on iOS and Android" src="images/tooltips-light.png">
</picture>

For more information, see [Display tooltips](https://learn.microsoft.com/dotnet/maui/user-interface/tooltips).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
