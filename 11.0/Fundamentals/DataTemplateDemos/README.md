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

.NET Multi-platform App UI (.NET MAUI) data templates define how each item in a `CollectionView` looks. This sample shows how to create a `DataTemplate`, and how a `DataTemplateSelector` chooses one at runtime based on the value of a data-bound property.

![The home page, inline template, data template selector, and no-template pages on iOS and Android, in the light theme on the left and the dark theme on the right](images/datatemplates.png)

## What's in the sample

- **No data template**: A `CollectionView` without a template shows only each item's `ToString()`.
- **Inline template**: A `DataTemplate` set inline as the `ItemTemplate`.
- **Template from a type**: A `DataTemplate` that creates `PersonView`, a custom `ContentView`.
- **Template selector**: `PersonDataTemplateSelector`, a `DataTemplateSelector`, shows people born in 1980 or later in green and everyone else in red.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `DataTemplates.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build DataTemplates/DataTemplates.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [.NET MAUI data templates](https://learn.microsoft.com/dotnet/maui/fundamentals/datatemplate)
- [Populate a CollectionView with data](https://learn.microsoft.com/dotnet/maui/user-interface/controls/collectionview/populate-data)
