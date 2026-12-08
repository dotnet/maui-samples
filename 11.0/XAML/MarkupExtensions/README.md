---
name: .NET MAUI - XAML markup extensions
description: This sample demonstrates how to use the various XAML markup extensions in .NET MAUI, and how to create your own.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: xaml-markupextensions
---

# XAML markup extensions

.NET Multi-platform App UI (.NET MAUI) XAML markup extensions help enhance the power and flexibility of XAML by allowing element attributes to be set from a variety of sources.

This sample covers the XAML extensions `x:Static`, `x:Reference`, `x:Type`, `x:Array`, and `x:Null`, and the .NET MAUI extensions `OnPlatform`, `OnIdiom`, and `AppThemeBinding`, plus `FontImageSource`. A custom `HslColorExtension` shows how to write your own markup extension. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/markupextensions-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/markupextensions-light.png">
  <img alt="The home page, x:Reference, x:Type, and AppThemeBinding pages on iOS and Android" src="images/markupextensions-light.png">
</picture>

For more information about this sample, see:

- [Consume XAML markup extensions](https://learn.microsoft.com/dotnet/maui/xaml/markup-extensions/consume)
- [Create XAML markup extensions](https://learn.microsoft.com/dotnet/maui/xaml/markup-extensions/create)

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The `FontImageSource` demo uses the [Ionicons](https://ionic.io/ionicons) font (MIT License); its license file is in `Resources/Fonts`.
