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

This .NET Multi-platform App UI (.NET MAUI) sample shows how to display a custom title view in the navigation bar with `NavigationPage.TitleView`, for an enhanced navigation experience.

![The menu page and title views with a slider, a search bar, and an image in the navigation bar on iOS and Android, in the light theme on the left and the dark theme on the right](images/titleview.png)

## What's in the sample

The menu page, `MainPage`, opens three demos:

- **Cross-Platform TitleView**: Sets a `Slider` as the `NavigationPage.TitleView` in XAML, and then cycles through 15 views with `NavigationPage.SetTitleView`.
- **iOS Extended TitleView**: Combines large titles (`PrefersLargeTitles`) and a hidden navigation bar separator (`HideNavigationBarSeparator`) with a search bar that looks like part of the navigation bar.
- **Android Extended TitleView**: Shows a title and a search bar together in the `TitleView`.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `NavigationPageTitleView.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build NavigationPageTitleView/NavigationPageTitleView.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Notes

- The iOS Extended TitleView demo is designed for iOS. On Android, it shows a standard navigation bar.
- The Android Extended TitleView demo is designed for Android. Its `TitleView` is 70 units high, so iOS clips it to its 44-point navigation bar.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the title view it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, including the navigation bar, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into. The iOS and Android navigation pages set `BarBackgroundColor` and `BarTextColor` to the same color tokens.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The coffee image is the 3D *Hot beverage* emoji from [Microsoft Fluent Emoji](https://github.com/microsoft/fluentui-emoji) (MIT License). Its license file is in `Resources/Images/Emoji`.

## Learn more

- [Display views in the navigation bar](https://learn.microsoft.com/dotnet/maui/user-interface/pages/navigationpage#display-views-in-the-navigation-bar)
