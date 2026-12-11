---
name: .NET MAUI - TabbedPage
description: "How to use a TabbedPage to navigate through a collection of pages (navigation)"
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-tabbedpage
---

# TabbedPage

This .NET Multi-platform App UI (.NET MAUI) sample shows how to use a `TabbedPage` to navigate through a collection of pages. The `TabbedPage` declares its child pages directly in XAML.

![A tab of the TabbedPage sample, showing the selected tab, its page hierarchy, and the tab bar, on iOS and Android, in the light theme on the left and the dark theme on the right](images/tabbedpage.png)

## What's in the sample

- **Tabs**: `AppTabbedPage` has four `NavigationPage` children, One to Four, and each one hosts its own `MainPage`.
- **Tab icons**: The icons are single-color SVG images, so the tab bar tints them to show the selected tab.
- **Bottom tabs on Android**: The `ToolbarPlacement` platform-specific moves the tabs to the bottom of the screen on Android.
- **MainPage**: Each page shows which tab it's on, the page hierarchy behind it, and a counter that each tab keeps separately.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `TabbedPage.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build TabbedPage/TabbedPage.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control and the navigation chrome, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The tab icons, `tab_one.svg` to `tab_four.svg` in `Resources/Images`, are the `looks_one` to `looks_4` icons of Material Icons Round. .NET MAUI converts them to PNG at build time, and `App.xaml` references them as `FileImageSource` resources.

## Learn more

- [Tabbed Page](https://learn.microsoft.com/dotnet/maui/user-interface/pages/tabbedpage)
- [TabbedPage toolbar placement on Android](https://learn.microsoft.com/dotnet/maui/android/platform-specifics/tabbedpage-toolbar-placement)
