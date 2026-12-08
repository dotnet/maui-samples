---
name: .NET MAUI - WorkingWithPopups
description: "How to use alert and action sheet APIs to ask users questions and guide them through tasks"
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-Pop-ups
---
# WorkingWithPopups

This sample demonstrates How to use alert and action sheet APIs to ask users questions and guide them through tasks in .NET MAUI applications.

The app is a `TabbedPage` with one tab per pop-up. The **Alerts** tab calls `DisplayAlertAsync`, the **ActionSheets** tab calls `DisplayActionSheetAsync`, and the **Prompts** tab calls `DisplayPromptAsync`. Each tab names the overload it uses and shows the answer that the pop-up returns. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/pop-ups-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/pop-ups-light.png">
  <img alt="The Alerts, ActionSheets, and Prompts tabs with a displayed alert, action sheet, and prompt on iOS and Android" src="images/pop-ups-light.png">
</picture>

For more information about this sample, see [Display pop-ups](https://learn.microsoft.com/dotnet/maui/user-interface/pop-ups).

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the buttons that display the pop-ups:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, including the tab bar, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`. The tab icons in `Resources/Images` are Material Icons Round SVG files, which .NET MAUI converts to PNG images at build time.
