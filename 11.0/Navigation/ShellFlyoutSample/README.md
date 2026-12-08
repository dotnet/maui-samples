---
name: .NET MAUI - Shell Flyout
description: "This sample demonstrates how to use Shell with a flyout and navigate between its pages of information (navigation)."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-shellflyout
---
# Shell Flyout

This sample demonstrates how to use `Shell` with a flyout and navigate between its pages of information.

The app's `Shell` has four `FlyoutItem` objects, each with one `ShellContent` that shows `MainPage`. `MainPage` shows where it lives in the Shell visual hierarchy (FlyoutItem, Tab, and ShellContent, with its route), and keeps the template's counter button. The flyout has a header, and its items use Material Icons Round glyphs. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/shellflyoutsample-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/shellflyoutsample-light.png">
  <img alt="The open Shell flyout with items One to Four, and MainPage showing the FlyoutItem, Tab, and ShellContent it belongs to, on iOS and Android" src="images/shellflyoutsample-light.png">
</picture>

For more information about the sample see [Shell flyout](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/flyout).

## Styling and assets

All styling lives in resource dictionaries, so the pages contain little more than the navigation they demonstrate:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, including `Shell`, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into. It also defines the `IconOne` to `IconFour` flyout icons, and the styles that the `Shell.ItemTemplate` in `AppShell.xaml` uses. The template shows each flyout icon glyph in a `Label`, and highlights the current item with triggers on the `IsChecked` property that Shell sets.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`, and the glyphs are listed in `Resources/Styles/MaterialIcons.cs`.
