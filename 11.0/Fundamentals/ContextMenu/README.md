---
name: .NET MAUI - Context Menus
description: This sample demonstrates creating context menus using a MenuFlyout.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: fundamentals-contextmenu
---

# Context menus

This sample shows how to add a context menu to a .NET Multi-platform App UI (.NET MAUI) control with `FlyoutBase.ContextFlyout`. Right-click the comment editor on Windows or Mac Catalyst to open a `MenuFlyout` whose items increase or decrease the font size, or clear the text. The Save button also shows a tooltip when you hover over it. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/contextmenu-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/contextmenu-light.png">
  <img alt="The comment page on iOS and Android" src="images/contextmenu-light.png">
</picture>

For more information, see [Display a context menu in a .NET MAUI desktop app](https://learn.microsoft.com/dotnet/maui/user-interface/context-menu).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
