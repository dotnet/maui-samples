---
name: .NET MAUI - Weather '21
description: Weather '21 application that demonstrates UI techniques for adapting UI to desktop and mobile form factors, integrating with native platform-specific features, and supporting light and dark appearance themes.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: apps-weathertwentyone
---

# Weather '21

Weather '21 is a .NET Multi-platform App UI (.NET MAUI) weather app with a responsive UI that adapts to desktop and mobile form factors, and integrates with native platform features. You learn how to use Shell and `OnIdiom` to adapt one UI to phones and desktops, and how to add app actions, a system tray icon, and notifications.

![Weather '21 on Windows, Android, iOS, and macOS](images/maui-weather-hero-sm.png)

## What's in the sample

- **Home**: The current conditions, wind, next 24 hours, and daily forecast widgets (`CurrentWidget`, `WindLiveWidget`, `Next24HrWidget`, and `Next7DWidget`). On desktop, a `WidgetsPanel` sits beside them, and `MenuBarItems` add **File**, **Locations**, and **View** menus.
- **Favorites**: Your saved locations in a `CollectionView`.
- **Map**: A wind map in a `WebView`.
- **Settings**: `RadioButton` controls that switch between the system, dark, and light themes by setting `UserAppTheme`.
- **Responsive layout**: `AppShell.xaml` shows a locked flyout on desktop and tablet, and a `TabBar` on phones. The pages use `OnIdiom` to change their columns, spacing, and visible widgets.

## Platform integrations

To demonstrate how easily you can enable platform-native integrations, the app adds a handful of features:

- **App actions**: `AppActions.SetAsync` adds **Check Current Weather** and **Add a Location** shortcuts that you access from the app icon.
- **System tray**: The `ITrayService` implementations add the .NET bot to the tray on Windows and the status bar on macOS.
- **Notifications**: The `INotificationService` implementations show a notification when you click the bot.

![App actions on iOS, macOS, Windows, and Android, and notifications on macOS and Windows](images/platform-integrations.png)

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `src/WeatherTwentyOne.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build src/WeatherTwentyOne/WeatherTwentyOne.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

The WeatherTwentyOne project is a multi-targeted SDK project that can run on Android, iOS, macOS, and Windows. In Visual Studio, pick the target from the run menu.

![The Visual Studio run menu with the Android Device and iOS Device targets](images/run-static-profiles.png)

## Notes

- The tray icon and notifications are implemented for Windows and Mac Catalyst only, in `Platforms/Windows` and `Platforms/MacCatalyst`.
- The [devops](devops/devops.md) folder has GitHub Actions and Azure DevOps pipelines that build the app on macOS and Windows.

## Learn more

- [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/)
- [.NET MAUI on GitHub](https://github.com/dotnet/maui)
- [App actions](https://learn.microsoft.com/dotnet/maui/platform-integration/appmodel/app-actions)
- [Display a menu bar in a desktop app](https://learn.microsoft.com/dotnet/maui/user-interface/menu-bar)
