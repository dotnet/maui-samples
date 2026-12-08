---
name: .NET MAUI - FlyoutPageNavigation
description: "This sample demonstrates how to use a FlyoutPage and navigate between its pages of information in .NET MAUI."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-flyoutpagenavigation
---

# FlyoutPageNavigation

This .NET Multi-platform App UI (.NET MAUI) sample shows how to use a `FlyoutPage` and navigate between its pages of information. The app is a small personal organiser, with a flyout that lists Contacts, TodoList, and Reminders.

![The flyout with the Contacts, TodoList, and Reminders items, and the Contacts, to-do list, and reminders detail pages on iOS and Android, in the light theme on the left and the dark theme on the right](images/flyoutpagenavigation.png)

## What's in the sample

A `FlyoutPage` manages two related pages of information: a flyout page that presents items, and a detail page that displays the details about items on the flyout page. The flyout page typically contains a header and a list, where each list item can navigate to a different detail page.

- **Flyout**: `FlyoutMenuPage` has a header and a `CollectionView` of `FlyoutPageItem` objects, each with a title, an icon, and the type of its detail page.
- **Navigation**: Selecting an item sets the `FlyoutPage.Detail` property to a new `NavigationPage` that shows the matching page, and then closes the flyout by setting `IsPresented` to `false`.
- **Contacts**: `ContactsPage`, the first detail page, lists contacts.
- **TodoList**: `TodoListPage` lists to-do items.
- **Reminders**: `ReminderPage` lists reminders.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `FlyoutPageNavigation.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build FlyoutPageNavigation/FlyoutPageNavigation.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Notes

- On Windows, `MainPage` sets `FlyoutLayoutBehavior` to `Popover`.
- When the flyout and detail are shown side by side in split mode, selecting an item doesn't close the flyout.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, including `NavigationPage`, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`. The flyout icons (`contacts.svg`, `todo.svg`, `reminders.svg`, and `hamburger.svg`) are Material Icons Round SVGs, which .NET MAUI converts to PNG images at build time.
- The contacts, to-do items, and reminders in `SampleData.cs` are made-up sample data.

## Learn more

- [FlyoutPage](https://learn.microsoft.com/dotnet/maui/user-interface/pages/flyoutpage)
- [NavigationPage](https://learn.microsoft.com/dotnet/maui/user-interface/pages/navigationpage)
