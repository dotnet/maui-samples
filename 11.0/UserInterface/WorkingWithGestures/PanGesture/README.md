---
name: .NET MAUI - PanGesture
description: "This sample demonstrates using the PanGestureRecognizer class to implement dragging functionality in .NET MAUI."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: gestures-pangesture
---

# PanGesture

This sample shows how to use the .NET Multi-platform App UI (.NET MAUI) `PanGestureRecognizer` to pan an image that's larger than its viewport. A reusable `PanContainer` wraps a 1024x768 jungle scene and moves it with your finger, stopping at the image's edges.

The app has a XAML tab and a C# tab that build the same page both ways. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/pangesture-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/pangesture-light.png">
  <img alt="The pan page with the jungle scene on iOS and Android" src="images/pangesture-light.png">
</picture>

For more information about this sample, see [Recognize a pan gesture](https://learn.microsoft.com/dotnet/maui/fundamentals/gestures/pan).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The jungle scene is composed from [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License). The license file is in `Resources/Images/Emoji`.
