---
name: .NET MAUI - Grid
description: This sample demonstrates how to use the .NET MAUI Grid to organize its children into rows and columns, which can have proportional or absolute sizes.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-grid
---

# Grid

This sample demonstrates how to use the .NET Multi-platform App UI (.NET MAUI) `Grid` to organize its children into rows and columns, which can have proportional or absolute sizes.

The demos cover row and column definitions, the simplified definition syntax, spacing, cell alignment, nested grids, and a calculator keypad. Most demos have a XAML page and an equivalent C# page, which you open from the home page.

![The home page and the rows and columns, calculator, and nested grids pages on iOS and Android, in the light theme on the left and the dark theme on the right](images/grid.png)

For more information about this sample, see [.NET MAUI Grid](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/grid).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs. The C# pages look them up with `AppResources.Color` and `AppResources.Style`.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
