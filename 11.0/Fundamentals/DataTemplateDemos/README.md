---
name: .NET MAUI - Data templates
description: This sample demonstrates creating a DataTemplate to specify the appearance of data being displayed by a CollectionView, and using a DataTemplateSelector to select a DataTemplate at runtime per item in the CollectionView.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: fundamentals-datatemplates
---

# Data templates

.NET Multi-platform App UI (.NET MAUI) data templates define how each item in a `CollectionView` looks. A `DataTemplateSelector` can choose a `DataTemplate` at runtime based on the value of a data-bound property.

This sample starts with a list that has no template and shows only `ToString()`. It then defines a `DataTemplate` inline and as a custom `ContentView`, and finishes with a `DataTemplateSelector` that shows people born in 1980 or later in green and everyone else in red. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/datatemplates-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/datatemplates-light.png">
  <img alt="The home page, inline template, data template selector, and no-template pages on iOS and Android" src="images/datatemplates-light.png">
</picture>

For more information about this sample, see [.NET MAUI data templates](https://learn.microsoft.com/dotnet/maui/fundamentals/datatemplate).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
