---
name: .NET MAUI - Working with Fonts
description: "Changing fonts attributes in .NET MAUI user interfaces (UI)"
page_type: sample
languages:
- csharp
- xaml
products:
- maui
urlFragment: workingwithfonts
---

# Working with Fonts in .NET MAUI

This sample bundles a custom font (Lobster), registers it in `MauiProgram.cs`, and uses it with `FontFamily`. It also sets `FontAttributes` and `FontSize` on labels, and uses a `FormattedString` to mix font settings within one label. Each demo has an equivalent XAML and C# page. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/workingwithfonts-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/workingwithfonts-light.png">
  <img alt="The home page and the fonts demo pages on iOS and Android" src="images/workingwithfonts-light.png">
</picture>

For more information about this sample, see [Fonts in .NET MAUI](https://learn.microsoft.com/dotnet/maui/user-interface/fonts).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The demos use the [Lobster](https://fonts.google.com/specimen/Lobster) font (SIL Open Font License) and the platform's default font.
- The app's own UI uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0).
- The font license files are in `Resources/Fonts`.
