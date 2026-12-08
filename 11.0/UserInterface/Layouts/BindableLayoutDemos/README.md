---
name: .NET MAUI - BindableLayout
description: This sample demonstrates binding a layout class to a collection of items, and setting the appearance of each item with a DataTemplate.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-bindablelayout
---

# BindableLayout

This sample demonstrates how to use the .NET Multi-platform App UI (.NET MAUI) `BindableLayout`, which enables any layout class that derives from the `Layout` class to generate its content by binding to a collection of items, with the option to set the appearance of each item with a `DataTemplate`.

A profile screen is the example. One page uses `ItemTemplate` and `ItemTemplateSelector` for followers and favorite technologies. The other pages show what to display when there's no data: `EmptyView` as a string or as views, `EmptyViewTemplate`, a template selector, data that loads later, and swapping the empty view at runtime. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/bindablelayout-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/bindablelayout-light.png">
  <img alt="The home page, the profile page, and the empty view pages on iOS and Android" src="images/bindablelayout-light.png">
</picture>

For more information about this sample, see [.NET MAUI BindableLayout](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/bindablelayout).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`. Inter Italic is included for the empty view text.
- The images are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Emoji` with their license file, so the sample works offline.
