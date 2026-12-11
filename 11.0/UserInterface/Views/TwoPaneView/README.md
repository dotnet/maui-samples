---
name: .NET MAUI - TwoPaneView
description: This sample contains a TwoPaneView playground to experiment
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-controls-twopaneview
---

# TwoPaneView

The .NET Multi-platform App UI (.NET MAUI) `TwoPaneView` from the `Microsoft.Maui.Controls.Foldable` package shows two panes of content side by side, stacked, or one at a time. On Android foldable and dual-screen devices it adapts to the hinge or fold; on other devices it works as a resizable split view. This sample is a `TwoPaneView` playground.

![The TwoPaneView playground with its two panes side by side on Mac Catalyst, in the light theme on the left and the dark theme on the right](images/twopaneview.png)

## What's in the sample

Use the sliders and pickers in the first pane to change the `TwoPaneView`, and watch the panes rearrange:

- **Mode thresholds**: Sliders for `MinTallModeHeight` and `MinWideModeWidth`. Raise `MinWideModeWidth` above the window width to stack the panes instead.
- **Pane lengths**: Sliders for `Pane1Length` and `Pane2Length`.
- **Configuration**: Pickers for `PanePriority`, `TallModeConfiguration`, and `WideModeConfiguration`.
- **Diagnostics**: The span mode and hinge angle that `DualScreenInfo` reports.
- **Pane 2**: The second pane. On wide windows (Mac, iPad, desktop, and unfolded foldables) it appears side by side with the first.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `TwoPaneViewSample.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build TwoPaneViewSample.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Notes

- Hinge and span detection only works on Android foldable and dual-screen devices that support the Jetpack Window Manager API. This requires the `UseFoldable()` call in `MauiProgram.cs` and the `ConfigurationChanges` values on `MainActivity`.
- Most details from the [Xamarin.Forms TwoPaneView](https://learn.microsoft.com/xamarin/xamarin-forms/app-fundamentals/dual-screen/twopaneview) docs still apply.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [.NET MAUI TwoPaneView](https://learn.microsoft.com/dotnet/maui/user-interface/controls/twopaneview)
