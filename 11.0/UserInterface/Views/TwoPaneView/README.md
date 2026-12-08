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

The .NET Multi-platform App UI (.NET MAUI) `TwoPaneView` from the `Microsoft.Maui.Controls.Foldable` package shows two panes of content side by side, stacked, or one at a time. On Android foldable and dual-screen devices it adapts to the hinge or fold; on other devices it works as a resizable split view.

This sample is a `TwoPaneView` playground. Use the sliders and pickers in the first pane to set `MinTallModeHeight`, `MinWideModeWidth`, `Pane1Length`, `Pane2Length`, `PanePriority`, `TallModeConfiguration`, and `WideModeConfiguration`, and watch the panes rearrange. On wide windows (Mac, iPad, desktop, and unfolded foldables) the second pane appears side by side with the first. Raise `MinWideModeWidth` above the window width to stack the panes instead. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/twopaneview-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/twopaneview-light.png">
  <img alt="The TwoPaneView playground with its two panes side by side on Mac Catalyst" src="images/twopaneview-light.png">
</picture>

For more information about this sample, see [.NET MAUI TwoPaneView](https://learn.microsoft.com/dotnet/maui/user-interface/controls/twopaneview).

## Notes

- Hinge and span detection only works on Android foldable and dual-screen devices that support the Jetpack Window Manager API. This requires the `UseFoldable()` call in `MauiProgram.cs` and the `ConfigurationChanges` values on `MainActivity`.
- Most details from the [Xamarin.Forms TwoPaneView](https://learn.microsoft.com/xamarin/xamarin-forms/app-fundamentals/dual-screen/twopaneview) docs still apply.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
