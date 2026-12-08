---
name: .NET MAUI - PinchGesture
description: "This sample demonstrates using the PinchGestureRecognizer class to implement interactive zoom functionality in .NET MAUI."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: gestures-pinchgesture
---

# PinchGesture

This sample shows how to use a `PinchGestureRecognizer` to zoom in on content at the point where you pinch. A reusable `PinchToZoomContainer` wraps a world map and scales and moves it as you pinch. The demo has a XAML version and an equivalent C# version, and the home page explains how to pinch on a device, in a simulator, or on a trackpad.

![The home page and the pinch to zoom page on iOS, in the light theme on the left and the dark theme on the right](images/pinchgesture.png)

For more information about this sample, see [Recognize a pinch gesture](https://learn.microsoft.com/dotnet/maui/fundamentals/gestures/pinch).

## Notes

- Pinching needs two fingers. In the iOS Simulator, hold Option and drag; in the Android Emulator, hold Ctrl and drag; on a Mac, pinch on the trackpad.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The world map is a [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled as a vector image so it stays sharp when zoomed. Its license file is in `Resources/Images/Emoji`.
