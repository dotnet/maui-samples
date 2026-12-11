---
name: .NET MAUI - Control gallery
description: This sample shows the .NET MAUI controls, one focused demo page each, grouped by category and themed for light and dark mode.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-controlgallery
---

# Control gallery

This .NET Multi-platform App UI (.NET MAUI) sample shows each supported control on its own demo page. Browse the controls by category, or search and filter them, and see how they look in the light and dark themes.

![The Control Gallery home page on iOS in the light theme and on Android in the dark theme](images/home.png)

## What's in the sample

The user interface of a .NET MAUI app is built from pages, layouts, and views, which map to the native controls of each platform. The gallery groups them into seven categories:

- **Layouts**: `AbsoluteLayout`, `Border`, `ContentView`, `FlexLayout`, `Grid`, `HorizontalStackLayout`, `RelativeLayout`, `ScrollView`, `StackLayout`, and `VerticalStackLayout`.
- **Input**: `Button`, `CheckBox`, `DatePicker`, `Editor`, `Entry`, `ImageButton`, `Picker`, `RadioButton`, `SearchBar`, `Slider`, `Stepper`, `Switch`, and `TimePicker`.
- **Display**: `ActivityIndicator`, `BoxView`, `Image`, `Label`, and `ProgressBar`. The `BoxView` page paints with `Color` and with the `Fill` property, which takes any `Brush`, such as a `LinearGradientBrush` or `RadialGradientBrush`.
- **Collections**: `CarouselView`, `CollectionView`, `IndicatorView`, `RefreshView`, and `SwipeView`.
- **Shapes and graphics**: `Ellipse`, `GraphicsView`, `Line`, `Path`, `Polygon`, `Polyline`, and `Rectangle`.
- **Pages**: `ContentPage`, `FlyoutPage`, `NavigationPage`, and `TabbedPage`.
- **Web**: `BlazorWebView` and `WebView`.

Every demo page uses the same header and card layout. Deprecated `ListView`, `TableView`, and cell-only pages aren't included; use the `CollectionView`, `Entry`, `Image`, `Switch`, `Label`, and layout pages instead.

![The CollectionView and SwipeView demo pages on iOS in the light theme, and the Grid and Button demo pages on Android in the dark theme](images/demos.png)

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `ControlGallery.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build ControlGallery/ControlGallery.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so the demo pages contain little more than the control they demonstrate:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, `Card`, and `DemoSurface` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The animal images used by the CarouselView, CollectionView, IndicatorView, and SwipeView demos are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License). They're bundled with the app in `Resources/Images/Animals`, with their license file.

## Learn more

- [.NET MAUI controls](https://learn.microsoft.com/dotnet/maui/user-interface/controls/)
- [.NET MAUI layouts](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/)
- [BoxView](https://learn.microsoft.com/dotnet/maui/user-interface/controls/boxview)
