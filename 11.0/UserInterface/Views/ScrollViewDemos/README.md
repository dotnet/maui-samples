---
name: .NET MAUI - ScrollView
description: This sample demonstrates how to use the .NET MAUI ScrollView.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-scrollview
---

# ScrollView

The .NET Multi-platform App UI (.NET MAUI) `ScrollView` is a view that scrolls its content, vertically by default. A `ScrollView` can have only a single child, although that child can be another layout. This sample shows a `ScrollView` as the root layout of a page, and as a child of a `Grid`.

![The home page, the color list, and the Black Cat demos on iOS and Android, in the light theme on the left and the dark theme on the right](images/home.png)

## What's in the sample

The home page lists the demos by category, and each demo page names the layout it demonstrates. Every demo comes in a XAML and a C# version.

- **Color list**: The page's content is a `ScrollView`, so the whole page scrolls. It shows every named color of the `Colors` class with a `BindableLayout`.
- **The Black Cat**: A `ScrollView` in the middle row of a `Grid` scrolls a story while the header and a button stay in place. A live `ScrollY` readout comes from the `Scrolled` event, and the button calls `ScrollToAsync`.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `ScrollViewDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build ScrollViewDemos/ScrollViewDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the `ScrollView` it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, `ListSurface`, and `Swatch` that pages opt into. The C# pages read the same styles from the application resources.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [ScrollView](https://learn.microsoft.com/dotnet/maui/user-interface/controls/scrollview)
