---
name: .NET MAUI - FlexLayout
description: This sample demonstrates how to use the .NET MAUI FlexLayout to wrap its children if there are too many to fit in a single row or column.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-flexlayout
---

# FlexLayout

This sample demonstrates how to use the .NET Multi-platform App UI (.NET MAUI) `FlexLayout`, which can arrange its children horizontally and vertically in a stack, and can also wrap its children if there are too many to fit in a single row or column.

It includes a simple stack, a wrapping photo gallery, the classic "holy grail" page layout, and catalog cards. Experiment pages let you change `FlexLayout` properties such as `Direction`, `Wrap`, `JustifyContent`, `Grow`, `Shrink`, and `Basis`, and see the effect right away. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/flexlayout-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/flexlayout-light.png">
  <img alt="The home page and the photo wrapping, holy grail, and experiment pages on iOS and Android" src="images/flexlayout-light.png">
</picture>

For more information about this sample, see [.NET MAUI FlexLayout](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/flexlayout).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The images are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Emoji` with their license file, so the sample works offline.
