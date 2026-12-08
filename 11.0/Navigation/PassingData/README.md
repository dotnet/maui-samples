---
name: .NET MAUI - PassingData
description: "This sample demonstrates how to pass data between pages when navigating"
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-passingdata
---
# PassingData

This sample demonstrates how to pass data between pages when navigating in .NET MAUI. The app shows different techniques for passing data including constructor parameters, BindingContext, and navigation parameters.

The sample includes both XAML and programmatic C# implementations to demonstrate different approaches to data passing and page creation in .NET MAUI applications.

The main page shows the date that the app passed to its constructor. Tap **Next Page** to push a second page whose `BindingContext` is set to a `Contact`; its labels display the contact through data bindings. Each page says how its data arrived. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/passingdata-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/passingdata-light.png">
  <img alt="The main page showing the date passed to its constructor, and the second page showing a contact passed as its BindingContext, on iOS and Android" src="images/passingdata-light.png">
</picture>

For more information about this sample, see [Pass data during navigation](https://learn.microsoft.com/dotnet/maui/user-interface/pages/navigationpage#pass-data-during-navigation).

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation code it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, including the `NavigationPage` bar, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into. `App.xaml` adds a few sample-specific styles, such as the contact avatar and the code snippets. The C# pages use the same styles through `AppResources` and `DemoChrome.cs`.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
