---
name: .NET MAUI - Working with Colors
description: "Working with the Colors enumeration in .NET MAUI (UI)"
page_type: sample
languages:
- csharp
- xaml
products:
- maui
urlFragment: workingwithcolors
---

# Working with Colors in .NET MAUI

This sample shows the ways to create and use colors in .NET MAUI. The C# page builds colors from the `Colors` class, `Color.FromRgb`, `FromRgba`, `FromHsla`, and `FromArgb`, and from app resources, and shows each one as a tile with the code that created it. The XAML page uses named colors, hex strings, and `ResourceDictionary` colors on buttons and swatches. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/workingwithcolors-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/workingwithcolors-light.png">
  <img alt="The home page and demo pages on iOS and Android" src="images/workingwithcolors-light.png">
</picture>

For more information about this sample, see [Colors](https://learn.microsoft.com/dotnet/maui/user-interface/graphics/colors).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs. The demonstrated colors keep the same values in both themes.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
