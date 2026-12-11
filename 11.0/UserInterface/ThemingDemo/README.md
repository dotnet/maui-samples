---
name: .NET MAUI - Theming
description: This sample demonstrates how to create themes for .NET MAUI apps, and change the theme at runtime.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-theming
---

# Theming

You can theme .NET Multi-platform App UI (.NET MAUI) apps by creating a `ResourceDictionary` for each theme, and then loading the resources with the `DynamicResource` markup extension. This sample shows an app that uses theming, and lets you change the theme at runtime.

## What's in the sample

- **Themes**: `Themes/LightTheme.xaml` and `Themes/DarkTheme.xaml` are `ResourceDictionary` files that define the same color keys. `App.xaml` merges the light theme at startup, and its styles consume the colors with `DynamicResource`.
- **User Summary**: The home page uses `DynamicResource` for its background and the themed styles. Tap **MORE INFO** to open the details page, or the **Theme** toolbar item to change the theme.
- **User Details**: A second page that uses the same `DynamicResource` colors and styles.
- **Theme selection**: An `EnumPicker`, a `Picker` subclass that lists the values of the `Theme` enum. When you pick a theme, the page clears `Application.Current.Resources.MergedDictionaries` and adds the `LightTheme` or `DarkTheme` dictionary, so every `DynamicResource` reference updates.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `ThemingDemo.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build ThemingDemo/ThemingDemo.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Learn more

- [Theme a .NET MAUI app](https://learn.microsoft.com/dotnet/maui/user-interface/theming)
- [Resource dictionaries](https://learn.microsoft.com/dotnet/maui/fundamentals/resource-dictionaries)
