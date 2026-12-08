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

![The home page and the rows and columns, calculator, and nested grids pages on iOS and Android, in the light theme on the left and the dark theme on the right](images/grid.png)

## What's in the sample

Most demos have a XAML page and an equivalent C# page, which you open from the home page.

- **Rows and columns**: `RowDefinitions` and `ColumnDefinitions` with proportional and absolute sizes, and `Grid.ColumnSpan`.
- **Simplified syntax**: The same rows and columns defined as comma-separated values in `RowDefinitions` and `ColumnDefinitions`. This demo has a XAML page only.
- **Grid spacing**: The `RowSpacing` and `ColumnSpacing` properties.
- **Grid alignment**: Cell alignment with `HorizontalOptions` and `VerticalOptions`.
- **Nested grids**: A child `Grid` of color sliders inside the root `Grid`.
- **Calculator**: A calculator keypad layout that uses `Grid.ColumnSpan` to widen the 0 key.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `GridDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build GridDemos/GridDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs. The C# pages look them up with `AppResources.Color` and `AppResources.Style`.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [.NET MAUI Grid](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/grid)
- [.NET MAUI layouts](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/)
