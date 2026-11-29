---
name: .NET MAUI - Switch
description: This sample demonstrates how to use a .NET MAUI Switch in XAML with code-behind, and XAML data-binding scenarios.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-switch
---

# Switch

The .NET Multi-platform App UI (.NET MAUI) `Switch` control is a horizontal toggle button that can be manipulated by the user to toggle between on and off states, which are represented by a `boolean` value.

This sample demonstrates how to use a .NET MAUI `Switch` in XAML and code, how to set its colors, and how to respond to it with an event handler, a data trigger, and visual states.

The home page lists the demos by category. Each demo page names the API it uses, then shows the switches in a card with the result of toggling them, in light and dark themes. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/home-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/home-light.png">
  <img alt="The home page and the XAML, data binding, and visual states demos" src="images/home-light.png">
</picture>

For more information about this sample, see [.NET MAUI Switch](https://docs.microsoft.com/dotnet/maui/user-interface/controls/switch).

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the switches it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, `DemoSurface`, and `Result` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`. Inter has a separate file for each style, so the implicit `Label` style switches to the bold or italic file when `FontAttributes` changes.
