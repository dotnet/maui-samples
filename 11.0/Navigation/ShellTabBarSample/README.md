---
name: .NET MAUI - Shell Tabs
description: "This sample demonstrates how to use Shell with tabs and navigate between its pages of information (navigation)."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-shelltabs
---

# Shell Tabs

This .NET Multi-platform App UI (.NET MAUI) sample shows how to use `Shell` with tabs and navigate between its pages of information.

![A tab of the Shell tabs sample, showing the selected tab, its route, the Shell hierarchy, and the tab bar, on iOS and Android, in the light theme on the left and the dark theme on the right](images/shelltabbarsample.png)

## What's in the sample

- **Tab bar**: `AppShell` has a `TabBar` with four `Tab` objects, One to Four, and sets `Shell.FlyoutBehavior` to `Disabled`.
- **Tab content**: Each `Tab` has a `ShellContent` that creates `MainPage` from its `ContentTemplate` when you first open the tab.
- **Tab icons**: The icons are single-color SVG images, so the tab bar tints them to show the selected tab.
- **MainPage**: Each page shows which tab it's on, its route, the Shell hierarchy behind it, and a counter that each tab keeps separately.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `ShellTabBarSample.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build ShellTabBarSample/ShellTabBarSample.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control and the navigation chrome, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The tab icons, `tab_one.svg` to `tab_four.svg` in `Resources/Images`, are the `looks_one` to `looks_4` icons of Material Icons Round. .NET MAUI converts them to PNG at build time, and `App.xaml` references them as `FileImageSource` resources.

## Learn more

- [Shell tabs](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/tabs)
