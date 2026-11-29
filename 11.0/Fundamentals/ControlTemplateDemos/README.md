---
name: .NET MAUI - Control templates
description: This sample demonstrates using control templates to template custom controls and pages.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: fundamentals-controltemplates
---

# Control templates

.NET Multi-platform App UI (.NET MAUI) control templates enable you to define the visual structure of `ContentView` derived custom controls, and `ContentPage` derived pages. Control templates separate the user interface (UI) for a custom control, or page, from the logic that implements the control or page.

This sample shows `TemplateBinding` and `RelativeSource` bindings to a templated parent, applying a template with a style, and replacing a control's UI. It also binds a template to a view model, and templates whole pages with a `ContentPresenter`, including swapping templates at runtime and using `GetTemplateChild`. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/controltemplates-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/controltemplates-light.png">
  <img alt="The home page, TemplateBinding cards, compact template, and teal templated page on iOS and Android" src="images/controltemplates-light.png">
</picture>

For more information about this sample, see [.NET MAUI control templates](https://learn.microsoft.com/dotnet/maui/fundamentals/controltemplate).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The avatars are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Emoji` with their license file.
