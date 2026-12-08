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

This sample shows how to use the .NET Multi-platform App UI (.NET MAUI) `PanGestureRecognizer` to pan an image that's larger than its viewport. You learn how to handle the `PanUpdated` event and keep the content within its bounds.

![The pan page with the jungle scene on iOS, in the light theme on the left and the dark theme on the right](images/pangesture.png)

## What's in the sample

The app has a XAML tab and a C# tab that build the same page both ways:

- **PanContainer**: A reusable `ContentView` that wraps a 1024x768 jungle scene and moves it with your finger in the `PanUpdated` event, stopping at the image's edges.
- **XAML tab**: The page built in XAML, in `HomePage.xaml`.
- **C# tab**: The same page built in C#, in `HomePageCS.cs`.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `PanGesture.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build PanGesture/PanGesture.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The jungle scene is composed from [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License). The license file is in `Resources/Images/Emoji`.

## Learn more

- [Recognize a pan gesture](https://learn.microsoft.com/dotnet/maui/fundamentals/gestures/pan)
