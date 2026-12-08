---
name: .NET MAUI - TitleBar
description: This sample demonstrates how to use the .NET MAUI TitleBar on Windows.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-titlebar
---

# TitleBar

The .NET Multi-platform App UI (.NET MAUI) `TitleBar` lets you replace a window's title bar with your own, to match the personality of your app. This sample defines a `TitleBar` on its `Window`, and shows how to change it at runtime.

![The title bar settings page on Mac Catalyst, in the light theme on the left and the dark theme on the right](images/titlebardemo.png)

## What's in the sample

`MainWindow.xaml` sets `Window.TitleBar` to a `TitleBar` with a title, subtitle, and a `SearchBar`. The settings page changes the title bar at runtime, in four groups:

- **Text**: Edit the `Title` and `Subtitle`, which are bound to a view model.
- **Content**: Turn the `Icon`, the `LeadingContent`, the center `Content`, and the `TrailingContent` on and off.
- **Layout**: Switch between the standard and tall heights with `HeightRequest`, and hide the title bar with `IsVisible`.
- **Colors**: Set the `BackgroundColor` and `ForegroundColor` of the title bar.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `TitleBarDemo.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build TitleBarDemo/TitleBarDemo.csproj -t:Run -f net11.0-maccatalyst
   ```

   For other platforms, use `net11.0-windows10.0.19041.0`, `net11.0-ios`, or `net11.0-android`.

## Notes

- `TitleBar` is only available on Mac Catalyst and Windows. The app also runs on iOS and Android, where the window has no title bar and the settings have no visible effect.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs. `Resources/Styles/TitleBarStyles.xaml` styles the views inside the title bar.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [.NET MAUI TitleBar](https://learn.microsoft.com/dotnet/maui/user-interface/controls/titlebar)
