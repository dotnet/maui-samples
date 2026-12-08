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

![The home page and the stylish header, chessboard, and proportional position pages on iOS and Android, in the light theme on the left and the dark theme on the right](images/absolutelayout.png)

## What's in the sample

Each demo has a XAML page and an equivalent C# page, which you open from the home page. Each page describes what it demonstrates and shows the `AbsoluteLayout` in a card, in light and dark themes.

- **Stylish header**: A header built from absolute coordinates, where each child's `AbsoluteLayout.LayoutBounds` sets an absolute position and size.
- **Proportional position**: Views pinned to the edges and the center with `LayoutFlags="PositionProportional"`.
- **Chessboard**: A proportional chessboard with `LayoutFlags="All"`, which makes position and size proportional.
- **Proportional coordinates**: Fractional rectangles converted to proportional `LayoutBounds`.
- **Simple overlay**: A busy overlay over page content, where both children fill the layout.
- **Bouncing text**: Text that bounces across the layout as a timer calls `AbsoluteLayout.SetLayoutBounds` with proportional positions.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `AbsoluteLayoutDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build AbsoluteLayoutDemos/AbsoluteLayoutDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs. The C# pages look them up with `AppResources.Color` and `AppResources.Style`.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`. Inter Italic is included for the stylish header.

## Learn more

- [.NET MAUI AbsoluteLayout](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/absolutelayout)
- [.NET MAUI layouts](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/)
