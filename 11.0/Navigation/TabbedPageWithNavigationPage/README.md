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

This sample demonstrates Tabbed page with nested navigation page for hierarchical content in .NET MAUI applications.

The app's `TabbedPage` has three tabs. Today and Settings are `ContentPage` objects, and Schedule is a `NavigationPage` that wraps `SchedulePage`. On the Schedule tab, **Upcoming Appointments** calls `PushAsync` to open a page inside the tab, so the tab bar stays visible, and **Back** calls `PopAsync`. The pages show a short list of sample appointments and settings. The `*CS.cs` files build the same pages in C#.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/tabbedpagewithnavigationpage-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/tabbedpagewithnavigationpage-light.png">
  <img alt="The Today, Schedule, and Upcoming pages of the TabbedPage, with appointment lists and the Today, Schedule, and Settings tab bar, on iOS and Android" src="images/tabbedpagewithnavigationpage-light.png">
</picture>

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control and the navigation chrome, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The tab icons `today.svg`, `schedule.svg`, and `settings.svg` are the `today`, `calendar_month`, and `settings` icons of Material Icons Round. .NET MAUI converts them to the PNG files that the pages reference, such as `IconImageSource="schedule.png"`.
