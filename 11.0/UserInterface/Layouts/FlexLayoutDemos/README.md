---
name: .NET MAUI - FlexLayout
description: This sample demonstrates how to use the .NET MAUI FlexLayout to wrap its children if there are too many to fit in a single row or column.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-flexlayout
---

# FlexLayout

This sample demonstrates how to use the .NET Multi-platform App UI (.NET MAUI) `FlexLayout`, which can arrange its children horizontally and vertically in a stack, and can also wrap its children if there are too many to fit in a single row or column.

![The home page and the photo wrapping, holy grail, and experiment pages on iOS and Android, in the light theme on the left and the dark theme on the right](images/flexlayout.png)

## What's in the sample

The home page opens each demo. The experiment pages let you change `FlexLayout` properties and see the effect right away.

- **Simple stack**: A simple stack built with `Direction`, `AlignItems`, and `JustifyContent`.
- **Photo wrapping**: A wrapping photo gallery, where `Wrap` moves images that don't fit onto a new row.
- **Holy grail layout**: The classic "holy grail" page layout, built from nested `FlexLayout` objects with `FlexLayout.Grow`, `FlexLayout.Basis`, and `FlexLayout.Order`.
- **Catalog items**: Catalog cards that grow, reorder, and align their children with `FlexLayout.Order` and `FlexLayout.Grow`.
- **Experiment**: Change the number of items and the `Direction`, `Wrap`, `JustifyContent`, `AlignItems`, and `AlignContent` properties.
- **Basis experiment**: The `FlexLayout.Basis` attached property, in device-independent units or as a fraction of the column.
- **Grow experiment**: The `FlexLayout.Grow` attached property, which shares the free space between children.
- **Shrink experiment**: The `FlexLayout.Shrink` attached property, which sets how much children shrink when they don't fit.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `FlexLayoutDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build FlexLayoutDemos/FlexLayoutDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The images are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Emoji` with their license file, so the sample works offline.

## Learn more

- [.NET MAUI FlexLayout](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/flexlayout)
- [.NET MAUI layouts](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/)
