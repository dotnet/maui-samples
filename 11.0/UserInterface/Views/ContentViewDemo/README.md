---
name: .NET MAUI - ContentView
description: This sample demonstrates how to create a custom, reusable CardView control using the .NET MAUI ContentView.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-contentview
---

# ContentView

The .NET Multi-platform App UI (.NET MAUI) `ContentView` is a control that enables the creation of custom, reusable controls.

This sample demonstrates how to create a custom `CardView` control, based on the `ContentView` class, and instantiate it in XAML, XAML with data bindings, and code. This sample also demonstrates how to use a `ControlTemplate` to override the layout of a custom control such as the `CardView` class.

The home page lists the demos by category. Each demo page names the API it uses, then shows the cards: `CardView` objects created in XAML and in code, and cards whose layout a `ControlTemplate` replaces. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/home-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/home-light.png">
  <img alt="The home page and the CardView and ControlTemplate demos on iOS and Android" src="images/home-light.png">
</picture>

For more information about this sample, see [.NET MAUI ContentView](https://docs.microsoft.com/dotnet/maui/user-interface/controls/contentview).

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the `CardView` controls it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into. Because `CardView` properties are bindable, an implicit style in `App.xaml` sets `CardColor` to the surface color of the current theme.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The `user.png` avatar is the 3D Person [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Avatars` with its license file.
