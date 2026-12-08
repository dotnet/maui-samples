---
name: .NET MAUI - NavigationPageTitleView
description: "Custom title view in navigation bar for enhanced navigation experience"
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-TitleView
---
# NavigationPageTitleView

This sample demonstrates Custom title view in navigation bar for enhanced navigation experience in .NET MAUI applications.

The menu page opens three demos. **Cross-Platform TitleView** sets a `Slider` as the `NavigationPage.TitleView` in XAML, and then cycles through 15 views with `NavigationPage.SetTitleView`. **iOS Extended TitleView** combines large titles and a hidden navigation bar separator with a search bar that looks like part of the navigation bar. **Android Extended TitleView** shows a title and a search bar together in the `TitleView`. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/titleview-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/titleview-light.png">
  <img alt="The menu page and title views with a slider, a search bar, and an image in the navigation bar on iOS and Android" src="images/titleview-light.png">
</picture>

For more information about this sample, see [Display views in the navigation bar](https://learn.microsoft.com/dotnet/maui/user-interface/pages/navigationpage#display-views-in-the-navigation-bar).

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the title view it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, including the navigation bar, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into. The iOS and Android navigation pages set `BarBackgroundColor` and `BarTextColor` to the same color tokens.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The coffee image is the 3D *Hot beverage* emoji from [Microsoft Fluent Emoji](https://github.com/microsoft/fluentui-emoji) (MIT License). Its license file is in `Resources/Images/Emoji`.
