---
name: .NET MAUI - Create a handler
description: This sample demonstrates how to create a .NET MAUI handler that implements a video player.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-createhandler
---

# Create a handler

This .NET Multi-platform App UI (.NET MAUI) sample builds a cross-platform `Video` control and a `VideoHandler` that maps it to the native video player on Android, iOS, Mac Catalyst, and Windows. You learn how to create a handler with a property mapper and a command mapper, and register it with `AddHandler`.

![The home page and video demo pages on iOS, in the light theme on the left and the dark theme on the right](images/createhandlerdemo.png)

## What's in the sample

The home page groups the demos into video sources and transport controls:

- **Play a web video**: A `Video` control with a URL as its `Source`.
- **Select a web video**: A `CollectionView` `SelectionChanged` handler that sets the `Video` control's `Source`.
- **Bind to the Video control**: `Source` bound to the `SelectedItem` of a `CollectionView`.
- **Play a video resource**: A `ResourceVideoSource` for a file in `Resources/Raw`, with a different file for each platform.
- **Play a library video**: A video from the device's library, picked with `MediaPicker` and played with a `FileVideoSource`.
- **Custom transport controls**: `AreTransportControlsEnabled` set to `False`, and Play, Pause, and Stop buttons that replace the platform's playback controls.
- **Custom position bar**: A custom `PositionSlider` bound to the video's `Position` and `Duration`.

## How it works

- `Controls/Video.cs` defines the cross-platform control and its bindable properties.
- `Handlers/VideoHandler.cs` defines the `PropertyMapper` and `CommandMapper`. The platform files, such as `Handlers/VideoHandler.Android.cs`, derive from `ViewHandler<Video, MauiVideoPlayer>` and implement the mappers for each platform.
- `Platforms/<platform>/MauiVideoPlayer.cs` wraps the native video player for each platform.
- `MauiProgram.cs` registers the handler with `handlers.AddHandler(typeof(Video), typeof(VideoHandler))`.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `VideoDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build VideoDemos/VideoDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Notes

- The web video demos stream from archive.org, so they need an internet connection.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [Create a custom control using handlers](https://learn.microsoft.com/dotnet/maui/user-interface/handlers/create)
- [Handlers](https://learn.microsoft.com/dotnet/maui/user-interface/handlers/)
