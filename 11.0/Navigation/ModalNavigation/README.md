---
name: .NET MAUI - Modal Pages
description: "This sample demonstrates how to navigate to modal pages (navigation)"
page_type: sample
languages:
- csharp
products:
- dotnet-maui
urlFragment: navigation-modal
---
# Modal Pages

This sample demonstrates how to navigate to modal pages.

For more information about the sample see [Perform modal navigation](https://learn.microsoft.com/dotnet/maui/user-interface/pages/navigationpage#perform-modal-navigation).

The main page lists contacts. Tap a contact to push a details page onto the modal stack with `PushModalAsync`; its **Dismiss** button calls `PopModalAsync`. The app doesn't use a `NavigationPage`, because modal navigation doesn't need one. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/modalnavigation-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/modalnavigation-light.png">
  <img alt="The contacts list and the modal contact details page on iOS and Android" src="images/modalnavigation-light.png">
</picture>

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation code it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into. `App.xaml` adds a few sample-specific styles, such as the contact avatar. The C# pages use the same styles through `AppResources` and `DemoChrome.cs`.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
