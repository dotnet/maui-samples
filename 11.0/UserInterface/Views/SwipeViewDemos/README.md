---
name: .NET MAUI - SwipeView
description: This sample demonstrates how to use the .NET MAUI SwipeView.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-swipeview
---

# SwipeView

The .NET Multi-platform App UI (.NET MAUI) `SwipeView` is a container control that wraps around an item of content, and provides context menu items that are revealed by a swipe gesture. This sample shows how to define swipe items, control how a swipe behaves, and respond to swipes in code.

![The home page and the swipe direction, icon and text colors, and swipe events demos on iOS and Android, in the light theme on the left and the dark theme on the right](images/home.png)

## What's in the sample

The home page lists the demos by category: swipe items, swipe behavior, and events and methods. Each demo page names the API it uses, then shows one or more swipe-enabled items in a card, with a hint that tells you which way to swipe.

- **Swipe direction**: Different swipe items in each of the four directions, with `LeftItems`, `RightItems`, `TopItems`, and `BottomItems`.
- **Shared swipe items**: A `SwipeItems` collection defined once in resources and reused by more than one `SwipeView`.
- **Custom swipe items**: Any view as a swipe item, with `SwipeItemView`.
- **Icon and text colors**: Swipe items themed with `IconColor` and `TextColor`.
- **Mode and behavior**: `SwipeItems.Mode` to reveal or execute the items, and `SwipeBehaviorOnInvoked` to close the `SwipeView` or leave it open after an item is invoked.
- **Swipe threshold**: A `Slider` that sets `Threshold`, the distance a swipe travels to reveal the items.
- **Swipe events**: The `SwipeStarted`, `SwipeChanging`, and `SwipeEnded` events.
- **Open and close**: `Open(OpenSwipeItem.LeftItems)` and `Close` to open and close a `SwipeView` from code.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `SwipeViewDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build SwipeViewDemos/SwipeViewDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Notes

- From iOS 26, a swipe to the right anywhere on a pushed page navigates back, so `MainPage` makes that back swipe wait for the swipe gesture of each `SwipeView` to fail: a swipe to the right on a `SwipeView` reveals its `LeftItems`, and anywhere else on the page it still goes back.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the `SwipeView` it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into. `SwipeRow` rounds the corners of a `SwipeView` and its swipe items, and `SwipeContent` gives the swipe content an opaque, theme-aware background.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`. The `favorite`, `delete`, and `share` swipe item icons are Material Icons Round glyphs saved as SVG files, which .NET MAUI converts to the PNG files that the pages reference.

## Learn more

- [.NET MAUI SwipeView](https://learn.microsoft.com/dotnet/maui/user-interface/controls/swipeview)
