---
name: .NET MAUI - TapGesture
description: "This sample demonstrates using the TapGestureRecognizer class to implement tap gesture recognition in .NET MAUI."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: gestures-tapgesture
---

# TapGesture

This sample shows how to recognize taps with `TapGestureRecognizer` in .NET Multi-platform App UI (.NET MAUI). One tab swaps an image on each tap from C#, another counts taps on a `Border` and changes its stroke color, and the third binds two recognizers to the same view-model command in XAML, using `CommandParameter` to tell them apart. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/tapgesture-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/tapgesture-light.png">
  <img alt="The image tap, border tap, and XAML binding tabs on iOS and Android" src="images/tapgesture-light.png">
</picture>

For more information about this sample, see [Recognize a tap gesture](https://learn.microsoft.com/dotnet/maui/fundamentals/gestures/tap).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The monkey image is a 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), and the black-and-white version is a grayscale copy of it. The license file is in `Resources/Images/Emoji`.
