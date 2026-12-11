---
name: .NET MAUI - SwipeGesture
description: "This sample demonstrates how to use the SwipeGestureRecognizer class to recognize swipe gestures in .NET MAUI."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: gestures-swipegesture
---

# SwipeGesture

This sample shows how to recognize swipe gestures in .NET Multi-platform App UI (.NET MAUI) with `SwipeGestureRecognizer`. Swipe the tile left, right, up, or down, and the page shows the direction you swiped.

![The home page and swipe demo pages on iOS, in the light theme on the left and the dark theme on the right](images/swipegesture.png)

## What's in the sample

Each demo has a XAML and a C# version:

- **Swipe events**: A `SwipeGestureRecognizer` for each `Direction`, handling the `Swiped` event.
- **Swipe commands**: Each recognizer's `Command` and `CommandParameter` bound to a view model.
- **Swipe container**: A reusable `SwipeContainer` that wraps any view and raises a `Swipe` event.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `SwipeGesture.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build SwipeGesture/SwipeGesture.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Notes

- On iOS 26 and later, a swipe right can start the system back gesture on the demo pages. Let go early to stay on the page.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [Recognize a swipe gesture](https://learn.microsoft.com/dotnet/maui/fundamentals/gestures/swipe)
