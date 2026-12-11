---
name: .NET MAUI - TabbedPageWithNavigationPage
description: "Tabbed page with nested navigation page for hierarchical content"
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-TabbedPageWithNavigationPage
---

# TabbedPageWithNavigationPage

This .NET Multi-platform App UI (.NET MAUI) sample shows a `TabbedPage` with a nested `NavigationPage` for hierarchical content.

![The Today, Schedule, and Upcoming pages of the TabbedPage, with appointment lists and the Today, Schedule, and Settings tab bar, on iOS and Android, in the light theme on the left and the dark theme on the right](images/tabbedpagewithnavigationpage.png)

## What's in the sample

The app's `TabbedPage` has three tabs. The pages show a short list of sample appointments and settings.

- **Today**: A `ContentPage`, so the tab has no navigation bar.
- **Schedule**: A `NavigationPage` that wraps `SchedulePage`. **Upcoming Appointments** calls `PushAsync` to open a page inside the tab, so the tab bar stays visible, and **Back** calls `PopAsync`.
- **Settings**: A `ContentPage`, like Today.
- **C# version**: The `*CS.cs` files build the same pages in C#.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `TabbedPageWithNavigationPage.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build TabbedPageWithNavigationPage/TabbedPageWithNavigationPage.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control and the navigation chrome, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The tab icons `today.svg`, `schedule.svg`, and `settings.svg` are the `today`, `calendar_month`, and `settings` icons of Material Icons Round. .NET MAUI converts them to the PNG files that the pages reference, such as `IconImageSource="schedule.png"`.

## Learn more

- [Tabbed Page](https://learn.microsoft.com/dotnet/maui/user-interface/pages/tabbedpage)
- [NavigationPage](https://learn.microsoft.com/dotnet/maui/user-interface/pages/navigationpage)
