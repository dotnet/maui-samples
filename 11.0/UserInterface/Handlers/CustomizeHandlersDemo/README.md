---
name: .NET MAUI - Customize a handler
description: This sample demonstrates how to customize a .NET MAUI handler.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-customizehandler
---

# Customize a handler

.NET Multi-platform App UI (.NET MAUI) handlers map cross-platform controls to native views on each platform. You can customize a handler to change the native view behind a control.

In this sample, each demo makes an `Entry` select all of its text when it gets focus. The demos modify the `EntryHandler` mapper for every `Entry`, limit the change to a `MyEntry` subclass, use the `HandlerChanged` and `HandlerChanging` events with conditional compilation, and put the platform code in partial methods under the *Platforms* folders. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/customizehandlersdemo-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/customizehandlersdemo-light.png">
  <img alt="The home page and demo pages on iOS and Android" src="images/customizehandlersdemo-light.png">
</picture>

For more information about this sample, see [Customize .NET MAUI controls with handlers](https://learn.microsoft.com/dotnet/maui/user-interface/handlers/customize).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
