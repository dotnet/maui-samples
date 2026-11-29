---
name: .NET MAUI - Shell Mixed Navigation
description: "This sample demonstrates how to use Shell with both tabs and a flyout, and navigate between its pages of information (navigation)."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-shellmixed
---
# Shell Mixed Navigation

This sample demonstrates how to use `Shell` with both tabs and a flyout, and navigate between its pages of information (navigation).

The app's `Shell` mixes flyout and tab navigation: three `FlyoutItem` objects show a single page, and the "Flyout Two" `FlyoutItem` contains four `Tab` objects, so it shows a tab bar. Every page is a `MainPage` that shows where it lives in the Shell visual hierarchy (FlyoutItem, Tab, and ShellContent, with its route), and keeps the template's counter button. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/shellmixedsample-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/shellmixedsample-light.png">
  <img alt="The open Shell flyout with four items, and MainPage inside the tabbed Flyout Two item showing the FlyoutItem, Tab, and ShellContent it belongs to, on iOS and Android" src="images/shellmixedsample-light.png">
</picture>

For more information about the sample see [Shell](https://learn.microsoft.com/dotnet/maui/fundamentals/shell).

## Styling and assets

All styling lives in resource dictionaries, so the pages contain little more than the navigation they demonstrate:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, including `Shell`, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into. It also defines the `IconOne` to `IconFour` flyout icons, and the styles that the `Shell.ItemTemplate` in `AppShell.xaml` uses. The template shows each flyout icon glyph in a `Label`, and highlights the current item with triggers on the `IsChecked` property that Shell sets.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`, and the glyphs are listed in `Resources/Styles/MaterialIcons.cs`. The tab icons (`tab_one.svg` to `tab_four.svg`) are monochrome Material Icons Round SVGs, which .NET MAUI converts to PNG images at build time, so the tab bar can tint them for the selected and unselected states.
