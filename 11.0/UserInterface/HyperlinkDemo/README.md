---
name: .NET MAUI - Hyperlinks
description: This sample demonstrates how Label and Span objects can be turned into hyperlinks.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-hyperlinks
---

# Hyperlinks

In a .NET Multi-platform App UI (.NET MAUI) app, the text displayed by `Label` and `Span` objects can be turned into hyperlinks by setting `TextColor` and `TextDecorations`, and adding a `TapGestureRecognizer` that opens the URL with `Launcher.OpenAsync`.

This sample shows inline hyperlinks on a `Label` and a `Span`, and reusable `HyperlinkLabel` and `HyperlinkSpan` classes that wrap the pattern behind a `Url` property. The link color adapts to the light and dark themes. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/hyperlinkdemo-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/hyperlinkdemo-light.png">
  <img alt="The hyperlinks page on iOS and Android" src="images/hyperlinkdemo-light.png">
</picture>

For more information about this sample, see [Create a hyperlink](https://learn.microsoft.com/dotnet/maui/user-interface/controls/label#create-a-hyperlink).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
