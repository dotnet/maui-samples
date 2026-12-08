---
name: .NET MAUI - WorkingWithNavigation
description: "How to perform hierarchical navigation through a stack of pages in .NET MAUI"
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-hierarchical
---
# WorkingWithNavigation

This sample demonstrates how to perform hierarchical navigation through a stack of pages in .NET MAUI. The app shows various navigation patterns including pushing pages to the navigation stack, popping pages, returning to the root page, inserting pages before other pages, and removing pages from the navigation stack.

The sample includes both programmatic C# pages and XAML-based pages to demonstrate different approaches to creating user interfaces and navigation in .NET MAUI.

Each page names the navigation API it demonstrates and shows its buttons in a card. Below the buttons, a *Navigation stack* card lists the pages on the stack, top page first, so you can watch `PushAsync`, `PopAsync`, `PopToRootAsync`, `InsertPageBefore`, and `RemovePage` change it. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/hierarchical-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/hierarchical-light.png">
  <img alt="Pages 1, 2, and 3 of the hierarchical navigation sample on iOS and Android, each with its navigation buttons and the current navigation stack" src="images/hierarchical-light.png">
</picture>

For more information about this sample, see [NavigationPage](https://learn.microsoft.com/dotnet/maui/user-interface/pages/navigationpage).

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation code it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, including the `NavigationPage` bar, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into. The C# pages use the same styles through `AppResources` and `CSharp/DemoChrome.cs`.
- `Controls/NavigationStackView` displays `Navigation.NavigationStack`. It isn't needed for navigation; it only makes the stack visible.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
