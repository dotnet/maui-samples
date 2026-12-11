---
name: .NET MAUI - Custom Window Buttons Handler
description: "Creating a custom handler to modify window buttons (maximize, minimize) in .NET MAUI"
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: windowbuttonshandler
---

# Custom Window Buttons Handler

This sample shows how to extend the .NET Multi-platform App UI (.NET MAUI) `Window` with `CanMinimize` and `CanMaximize` properties and map them to the native window through a custom `WindowHandler`. Turn a switch off and the window's own minimize or maximize button disappears from the title bar on Mac Catalyst, or is disabled on Windows. A small title bar preview and a status line mirror the current state. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/windowbuttonshandlerdemo-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/windowbuttonshandlerdemo-light.png">
  <img alt="The window buttons page with its minimize and maximize switches on Mac Catalyst" src="images/windowbuttonshandlerdemo-light.png">
</picture>

For more information, see [.NET MAUI windows](https://learn.microsoft.com/dotnet/maui/user-interface/controls/window) and [.NET MAUI handlers](https://learn.microsoft.com/dotnet/maui/user-interface/handlers/).

## Notes

- Desktop only: the project targets Mac Catalyst, and Windows when you build on Windows.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
