---
name: .NET MAUI - Hyperlinks
description: This sample demonstrates how Label and Span objects can be turned into hyperlinks.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-hyperlinks
---

# Hyperlinks

In a .NET Multi-platform App UI (.NET MAUI) app, the text displayed by `Label` and `Span` objects can be turned into hyperlinks by setting `TextColor` and `TextDecorations`, and adding a `TapGestureRecognizer` that opens the URL with `Launcher.OpenAsync`. This sample shows both inline links and reusable link classes.

![The hyperlinks page on iOS, in the light theme on the left and the dark theme on the right](images/hyperlinkdemo.png)

## What's in the sample

- **Inline links**: A `Label` and a `Span` with `TextColor`, `TextDecorations`, and a `TapGestureRecognizer` whose command calls `Launcher.OpenAsync`.
- **Reusable link classes**: `HyperlinkLabel` and `HyperlinkSpan` classes that wrap the pattern behind a `Url` property.
- **Theme-aware link color**: The link color adapts to the light and dark themes, with `AppThemeBinding` in XAML and `SetAppThemeColor` in the reusable classes.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `HyperlinkDemo.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build HyperlinkDemo/HyperlinkDemo.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [Create a hyperlink](https://learn.microsoft.com/dotnet/maui/user-interface/controls/label#create-a-hyperlink)
- [Launcher](https://learn.microsoft.com/dotnet/maui/platform-integration/appmodel/launcher)
