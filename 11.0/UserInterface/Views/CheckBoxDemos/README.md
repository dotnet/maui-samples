---
name: .NET MAUI - CheckBox
description: This sample demonstrates how to use a .NET MAUI CheckBox in code, XAML with code-behind, and XAML data-binding scenarios.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-checkbox
---

# CheckBox

The .NET Multi-platform App UI (.NET MAUI) `CheckBox` is a type of button that can either be checked or empty. When a checkbox is checked, it's considered to be on. When a checkbox is empty, it's considered to be off.

This sample demonstrates how to use a .NET MAUI `CheckBox` in code, XAML with code-behind, and XAML data-binding scenarios.

The home page lists the demos by category. Each demo page names the API it uses, then shows the check boxes in a card, with a preview of the text they style. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/demo-pages-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/demo-pages-light.png">
  <img alt="The home page and the XAML, visual states, and data binding demos on iOS and Android" src="images/demo-pages-light.png">
</picture>

For more information about this sample, see [.NET MAUI CheckBox](https://docs.microsoft.com/dotnet/maui/user-interface/controls/checkbox).

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the check boxes it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into. The visual states demo bases its page style on the keyed `DefaultCheckBox` style.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`. Inter has a separate file for each style, so the implicit `Label` style switches to the bold or italic file when `FontAttributes` changes.
