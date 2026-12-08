---
name: .NET MAUI - XAML markup extensions
description: This sample demonstrates how to use the various XAML markup extensions in .NET MAUI, and how to create your own.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: xaml-markupextensions
---

# XAML markup extensions

.NET Multi-platform App UI (.NET MAUI) XAML markup extensions help enhance the power and flexibility of XAML by allowing element attributes to be set from a variety of sources. This sample shows how to use the built-in markup extensions, and how to write your own with `IMarkupExtension<T>`.

![The home page, x:Reference, x:Type, and AppThemeBinding pages on iOS and Android, in the light theme on the left and the dark theme on the right](images/markupextensions.png)

## What's in the sample

The home page groups the demos into XAML extensions, .NET MAUI extensions, and a custom extension:

- **Static members**: `x:Static` reads `AppConstants.NormalFontSize` with different syntaxes, and `Math.PI` and `Math.E`.
- **Element references**: `x:Reference` binds a label's text and `Rotation` to a slider's `Value`.
- **Types**: Each button's `CommandParameter` is an `x:Type`, and tapping a button creates a view of that type.
- **Arrays**: An `x:Array` of `Color` values is the `ItemsSource` of a `CollectionView`.
- **Null values**: `x:Null` clears a `FontFamily` that an implicit style sets.
- **Per-platform values**: `OnPlatform` sets a `BoxView`'s color and size for each platform.
- **Per-idiom values**: `OnIdiom` sets a `BoxView`'s color and size for phone, tablet, and desktop.
- **Font icons**: `FontImageSource` draws a glyph from the Ionicons font as an image.
- **Theme-aware values**: `AppThemeBinding` picks a label's `TextColor` for the light or dark theme, directly and in a style.
- **HSL colors**: A custom `HslColorExtension` implements `IMarkupExtension<Color>` and builds each color from hue, saturation, luminosity, and alpha.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `MarkupExtensions.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build MarkupExtensions/MarkupExtensions.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The `FontImageSource` demo uses the [Ionicons](https://ionic.io/ionicons) font (MIT License); its license file is in `Resources/Fonts`.

## Learn more

- [Consume XAML markup extensions](https://learn.microsoft.com/dotnet/maui/xaml/markup-extensions/consume)
- [Create XAML markup extensions](https://learn.microsoft.com/dotnet/maui/xaml/markup-extensions/create)
