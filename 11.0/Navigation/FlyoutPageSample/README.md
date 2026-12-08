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

This sample demonstrates how to use a `FlyoutPage` and navigate between its pages of information.

The flyout lists three items, and selecting one sets the `FlyoutPage.Detail` property to a new `NavigationPage` that shows `MainPage`. `MainPage` explains how the app is built and keeps the template's counter button. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/flyoutpagesample-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/flyoutpagesample-light.png">
  <img alt="The FlyoutPage detail page with a rocket hero and a counter, and the open flyout with the Contacts, TodoList, and Reminders items on iOS and Android" src="images/flyoutpagesample-light.png">
</picture>

For more information about the sample see [FlyoutPage](https://learn.microsoft.com/dotnet/maui/user-interface/pages/flyoutpage).

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, including `NavigationPage`, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`. The flyout icons (`contacts.svg`, `todo.svg`, and `reminders.svg`) are Material Icons Round SVGs, which .NET MAUI converts to PNG images at build time.
