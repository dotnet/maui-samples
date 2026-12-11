---
name: .NET MAUI - LongPressGesture
description: "This sample demonstrates using the LongPressGestureRecognizer class to implement long press gesture recognition in .NET MAUI 11."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: gestures-longpressgesture
---

# Long press gesture

.NET Multi-platform App UI (.NET MAUI) 11 adds `LongPressGestureRecognizer`, which detects when the user presses and holds a view. This sample covers every part of it, one demo page each.

![The home page and long press demo pages on iOS, in the light theme on the left and the dark theme on the right](images/longpressgesture.png)

## What's in the sample

- **Press and hold**: A `Command`, and the `LongPressed` and `LongPressing` events, on a `BoxView`.
- **Press duration**: Three `MinimumPressDuration` values, and the `LongPressedEventArgs.Parameter` property.
- **Gesture state**: A log of the `LongPressing` event and the `State` property.
- **Press position**: `GetPosition` relative to the window and to views, with a marker where you pressed.
- **Tap and long press**: A `TapGestureRecognizer` and a `LongPressGestureRecognizer` on the same `Image`.
- **Two fingers**: A two-finger long press with `NumberOfTouchesRequired`.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `LongPressGesture.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build LongPressGesture/LongPressGesture.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Notes

- The two-finger demo (`NumberOfTouchesRequired`) works on iOS and Mac Catalyst only.
- Android ignores `MinimumPressDuration` and `AllowableMovement`, and its `LongPressing` event reports only `Completed`.
- The full `Started`, `Running`, `Completed`, and `Canceled` sequence is available on iOS and Mac Catalyst.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs. `Resources/Styles/DemoStyles.xaml` adds the sample's own chips, tiles, and readouts.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [Recognize a long press gesture](https://learn.microsoft.com/dotnet/maui/fundamentals/gestures/long-press)
