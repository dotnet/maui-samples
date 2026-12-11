---
name: .NET MAUI - Working with Fonts
description: "Changing fonts attributes in .NET MAUI user interfaces (UI)"
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: workingwithfonts
---

# Working with Fonts in .NET MAUI

This .NET Multi-platform App UI (.NET MAUI) sample bundles a custom font, Lobster, and uses it with `FontFamily`. You also learn how to set `FontAttributes` and `FontSize` on labels, and how to mix font settings within one label.

![The home page and the fonts demo pages on iOS, in the light theme on the left and the dark theme on the right](images/workingwithfonts.png)

## What's in the sample

The **Fonts** demo has an equivalent XAML page and C# page. Each page shows:

- **Custom font**: `Lobster-Regular.ttf`, registered in `MauiProgram.cs` with `AddFont` and the alias `Lobster`, and used with `FontFamily`.
- **Font attributes and size**: Labels in the platform's default font with `FontAttributes` such as `Bold` and `Italic`, and different `FontSize` values.
- **Formatted text**: A `FormattedString` whose `Span` elements each have their own font settings.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `WorkingWithFonts.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build WorkingWithFonts/WorkingWithFonts.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The demos use the [Lobster](https://fonts.google.com/specimen/Lobster) font (SIL Open Font License) and the platform's default font.
- The app's own UI uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0).
- The font license files are in `Resources/Fonts`.

## Learn more

- [Fonts in .NET MAUI](https://learn.microsoft.com/dotnet/maui/user-interface/fonts)
