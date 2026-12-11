---
name: .NET MAUI - FlyoutPage
description: "This sample demonstrates how to use a FlyoutPage and navigate between its pages of information (navigation)."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-flyoutpage
---

# FlyoutPage

This .NET Multi-platform App UI (.NET MAUI) sample shows how to use a `FlyoutPage` and navigate between its pages of information.

![The FlyoutPage detail page with a rocket hero and a counter, and the open flyout with the Contacts, TodoList, and Reminders items on iOS and Android, in the light theme on the left and the dark theme on the right](images/flyoutpagesample.png)

## What's in the sample

- **Flyout**: `FlyoutMenuPage` lists three `FlyoutPageItem` objects, Contacts, TodoList, and Reminders, in a `CollectionView`.
- **Navigation**: Selecting an item sets the `FlyoutPage.Detail` property to a new `NavigationPage` that shows `MainPage`, and then closes the flyout by setting `IsPresented` to `false`, unless the flyout is shown in split mode.
- **Detail page**: `MainPage` explains how the app is built and keeps the template's counter button. Each selection creates a new `MainPage`, so the count starts again at zero.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `FlyoutPageSample.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build FlyoutPageSample/FlyoutPageSample.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, including `NavigationPage`, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`. The flyout icons (`contacts.svg`, `todo.svg`, and `reminders.svg`) are Material Icons Round SVGs, which .NET MAUI converts to PNG images at build time.

## Learn more

- [FlyoutPage](https://learn.microsoft.com/dotnet/maui/user-interface/pages/flyoutpage)
