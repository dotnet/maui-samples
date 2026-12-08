---
name: .NET MAUI - Localization
description: This sample demonstrates how to localize .NET MAUI app strings, images, and app names.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: fundamentals-localization
---

# Localization

Localization is the process of adapting an app to meet the specific language or cultural requirements of a target market. A localized app automatically displays translated text based on the culture settings of the device.

This sample shows how to localize a .NET Multi-platform App UI (.NET MAUI) app. Text comes from `.resx` resource files through `x:Static`, a flag image is localized with each platform's resource folders, and the app name is localized for each platform. Change the device language to see the page in German, Spanish, French, Japanese, Chinese, and more. A settings page shows how setting `FlowDirection` to `RightToLeft` mirrors a page. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/localization-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/localization-light.png">
  <img alt="The localized page in English, German, and Japanese on iOS, and the right-to-left settings page on Android" src="images/localization-light.png">
</picture>

For more information about this sample, see [.NET MAUI localization](https://learn.microsoft.com/dotnet/maui/fundamentals/localization).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
