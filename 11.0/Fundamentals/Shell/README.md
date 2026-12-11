---
name: .NET MAUI - Shell
description: This sample demonstrates a .NET MAUI Shell app.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: fundamentals-shell
---

# Shell

This sample, Xaminals, is a small animal field guide built with .NET Multi-platform App UI (.NET MAUI) Shell. It shows how to build an app's flyout, tabs, navigation, and search with `Shell`.

![The Cats page and monkey details on iOS, and the flyout and search suggestions on Android, in the light theme on the left and the dark theme on the right](images/xaminals.png)

## What's in the sample

Shell reduces the complexity of app development by providing the fundamental features that most apps require, including a single place to describe the visual hierarchy of an app, a common navigation user experience, a URI-based navigation scheme that permits navigation to any page in the app, and an integrated search handler. Xaminals demonstrates:

- **Flyout**: A flyout with a header, footer, flyout items, and a Help menu item (`AppShell.xaml`, `Controls/FlyoutHeader.xaml`, `Controls/FlyoutFooter.xaml`).
- **Tabs**: Bottom tabs, with top tabs for Cats and Dogs in the Domestic tab.
- **Shell colors**: Per-section Shell colors, set with styles in `AppShell.xaml`.
- **Navigation**: Registered routes, and `GoToAsync` navigation that passes a string query parameter (cats and dogs) or an object (monkeys, elephants, and bears) to detail pages.
- **Search**: A `SearchHandler` with templated suggestions on every list page (`Controls/AnimalSearchHandler.cs`).
- **Back button**: A `BackButtonBehavior` with a custom icon and command on the monkey details page. Its `AccessibilityLabel` makes screen readers such as VoiceOver and TalkBack announce the icon-only button as "Back to monkeys".

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `Xaminals.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build Xaminals/Xaminals.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes.
- The app uses the [Nunito](https://github.com/googlefonts/nunito) typeface (SIL Open Font License). Its license file is in `Resources/Fonts`.
- The animal images and icons are [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Emoji` and `Resources/Images/Icons`, so the sample works offline. The license file is in `Resources/Images/Emoji`.

## Learn more

- [.NET MAUI Shell](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/)
- [.NET MAUI Shell navigation](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/navigation)
- [.NET MAUI Shell search](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/search)
