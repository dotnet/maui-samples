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

This sample demonstrates how to use a `FlyoutPage` and navigate between its pages of information in .NET MAUI.

A `FlyoutPage` manages two related pages of information: a flyout page that presents items, and a detail page that displays the details about items on the flyout page. The flyout page typically contains a header and a list, where each list item can navigate to a different detail page.

The app is a small personal organiser. Its flyout lists Contacts, TodoList, and Reminders. Selecting an item sets the `FlyoutPage.Detail` property to a new `NavigationPage` that shows the matching page, and then closes the flyout. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/flyoutpagenavigation-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/flyoutpagenavigation-light.png">
  <img alt="The flyout with the Contacts, TodoList, and Reminders items, and the Contacts, to-do list, and reminders detail pages on iOS and Android" src="images/flyoutpagenavigation-light.png">
</picture>

For more information about the sample see [FlyoutPage](https://learn.microsoft.com/dotnet/maui/user-interface/pages/flyoutpage).

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, including `NavigationPage`, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`. The flyout icons (`contacts.svg`, `todo.svg`, `reminders.svg`, and `hamburger.svg`) are Material Icons Round SVGs, which .NET MAUI converts to PNG images at build time.
- The contacts, to-do items, and reminders in `SampleData.cs` are made-up sample data.
