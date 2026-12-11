---
name: .NET MAUI - Respond to system theme changes
description: This sample demonstrates how to respond to system theme changes in .NET MAUI apps at runtime.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-systemthemes
---

# Respond to system theme changes

.NET Multi-platform App UI (.NET MAUI) apps can respond to system theme changes by consuming resources with the `AppThemeBinding` markup extension, and the `SetAppThemeColor` and `SetAppTheme<T>` extension methods. This sample shows an app that uses `AppThemeBinding` to switch between light and dark colors when the system theme changes.

## What's in the sample

- **Theme resources**: `App.xaml` defines a light and a dark version of each color, and styles whose setters choose between them with `AppThemeBinding`.
- **User Summary**: The home page sets its `BackgroundColor` with `AppThemeBinding`, and uses the themed label and button styles. Tap **MORE INFO** to open the details page.
- **User Details**: A second page that uses the same `AppThemeBinding` background and label styles.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `SystemThemesDemo.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build SystemThemesDemo/SystemThemesDemo.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Learn more

- [Respond to system theme changes](https://learn.microsoft.com/dotnet/maui/user-interface/system-theme-changes)
