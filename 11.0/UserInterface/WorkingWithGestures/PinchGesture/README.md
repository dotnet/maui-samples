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

This sample shows how to use a .NET Multi-platform App UI (.NET MAUI) `PinchGestureRecognizer` to zoom in on content at the point where you pinch. You learn how to scale and move a view as the pinch changes.

![The home page and the pinch to zoom page on iOS, in the light theme on the left and the dark theme on the right](images/pinchgesture.png)

## What's in the sample

- **Pinch to zoom**: A reusable `PinchToZoomContainer` wraps a world map and scales and moves it in the `PinchUpdated` event as you pinch. The demo has a XAML version and an equivalent C# version.
- **How to pinch**: The home page explains how to pinch on a device, in a simulator, or on a trackpad.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `PinchGesture.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build PinchGesture/PinchGesture.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Notes

- Pinching needs two fingers. In the iOS Simulator, hold Option and drag; in the Android Emulator, hold Ctrl and drag; on a Mac, pinch on the trackpad.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The world map is a [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled as a vector image so it stays sharp when zoomed. Its license file is in `Resources/Images/Emoji`.

## Learn more

- [Recognize a pinch gesture](https://learn.microsoft.com/dotnet/maui/fundamentals/gestures/pinch)
