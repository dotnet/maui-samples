---
name: .NET MAUI - TabbedPageSVGIcons
description: "Tabbed page navigation with SVG icons for tab items"
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-TabbedPageSVGIcons
---

# TabbedPageSVGIcons

This .NET Multi-platform App UI (.NET MAUI) sample shows `TabbedPage` navigation with SVG icons for the tab items.

![A tab of the TabbedPage with SVG icons, showing the icon file names, a large preview of the icon, and the tab bar with the Apple, Android, and Windows icons, on iOS and Android, in the light theme on the left and the dark theme on the right](images/tabbedpagesvgicons.png)

## What's in the sample

Each tab's icon is an SVG file in `Resources/Images`: `apple.svg`, `android.svg`, and `windows.svg`. .NET MAUI converts SVG images to PNG files at build time, so the pages set `IconImageSource` to `apple.png`, `android.png`, and `windows.png`. Each tab page names its icon files and shows the icon large. The tab bar tints the icons with the selected and unselected tab colors.

- **Tab 1**: A `ContentPage` with `IconImageSource` set to `apple.png`.
- **Tab 2**: A `ContentPage` with `IconImageSource` set to `android.png`.
- **Tab 3**: A `ContentPage` with `IconImageSource` set to `windows.png`.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `TabbedPageSVGIcons.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build TabbedPageSVGIcons/TabbedPageSVGIcons.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control and the navigation chrome, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The tab icons, `apple.svg`, `android.svg`, and `windows.svg`, are in `Resources/Images`.

## Learn more

- [Tabbed Page](https://learn.microsoft.com/dotnet/maui/user-interface/pages/tabbedpage)
- [Add images to a .NET MAUI app project](https://learn.microsoft.com/dotnet/maui/user-interface/images/images)
