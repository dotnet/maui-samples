---
name: .NET MAUI - RadioButton
description: This sample demonstrates how to use the .NET MAUI RadioButton.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-radiobutton
---

# RadioButton

The .NET Multi-platform App UI (.NET MAUI) `RadioButton` is a type of button that allows users to select one option from a set. Each option is represented by one radio button, and you can only select one radio button in a group. By default, each `RadioButton` displays text.

This sample demonstrates how to use the .NET MAUI `RadioButton`: text and image content, grouping in XAML and code, binding the selected value, visual states, and a control template.

The home page lists the demos by category. Each demo page names the API it uses, then shows the radio buttons in a card with the choice you made, in light and dark themes. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/home-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/home-light.png">
  <img alt="The home page, text and image content, and control template demos" src="images/home-light.png">
</picture>

For more information about this sample, see [.NET MAUI RadioButton](https://docs.microsoft.com/dotnet/maui/user-interface/controls/radiobutton).

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the radio buttons it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette. It also defines the brushes that the default `RadioButton` control template uses for its circle on iOS and Mac Catalyst.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, `DemoSurface`, and `Result` that pages opt into. The visual states and control template demos base their page styles on the keyed `DefaultRadioButton` style.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The animal images are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Animals` with their license file.
