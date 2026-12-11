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

![The home page and the vertical stack, nested stacks, and alignment pages on iOS and Android, in the light theme on the left and the dark theme on the right](images/stacklayout.png)

## What's in the sample

Each demo has a XAML page and an equivalent C# page, which you open from the home page. Each page describes the property it demonstrates and shows the `StackLayout` in a card, in light and dark themes.

- **Vertical stack**: A `StackLayout` that stacks its children from top to bottom.
- **Horizontal stack**: The `Orientation` property, set to `Horizontal`.
- **Child spacing**: The `Spacing` property, which adds space between each child.
- **Nested stacks**: Horizontal `StackLayout` objects inside a vertical `StackLayout`.
- **Alignment**: `HorizontalOptions` on the children of a vertical `StackLayout`.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `StackLayoutDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build StackLayoutDemos/StackLayoutDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs. The C# pages look them up with `AppResources.Color` and `AppResources.Style`.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [.NET MAUI StackLayout](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/stacklayout)
- [.NET MAUI layouts](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/)
