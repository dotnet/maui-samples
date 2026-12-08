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

This sample shows how to recognize taps with `TapGestureRecognizer` in .NET Multi-platform App UI (.NET MAUI). You learn how to handle the `Tapped` event in C#, and how to bind a tap to a view-model command in XAML.

![The image tap, border tap, and XAML binding tabs on iOS, in the light theme on the left and the dark theme on the right](images/tapgesture.png)

## What's in the sample

The app has three tabs:

- **Image tap**: A `TapGestureRecognizer` on an `Image` swaps its `Source` on each tap, from C#.
- **Border tap**: A `TapGestureRecognizer` on a `Border` counts the taps and changes the border's `Stroke` color.
- **XAML binding**: Two recognizers bind their `Command` to the same view-model command in XAML, using `CommandParameter` to tell them apart.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `TapGesture.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build TapGesture/TapGesture.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The monkey image is a 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), and the black-and-white version is a grayscale copy of it. The license file is in `Resources/Images/Emoji`.

## Learn more

- [Recognize a tap gesture](https://learn.microsoft.com/dotnet/maui/fundamentals/gestures/tap)
