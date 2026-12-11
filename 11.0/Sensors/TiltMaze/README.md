---
name: .NET MAUI - Tilt Maze
description: Tilt Maze is a game for .NET MAUI that uses the cross-platform Accelerometer included in .NET MAUI Essentials.
page_type: sample
languages:
- csharp
products:
- dotnet-maui
urlFragment: sensors-tiltmaze
---

# Tilt Maze

**Tilt Maze** is a game for .NET Multi-platform App UI (.NET MAUI) that uses the cross-platform [`Accelerometer`](https://learn.microsoft.com/dotnet/maui/platform-integration/device/sensors#accelerometer) included in .NET MAUI Essentials. Tilt your device to roll the marble through the maze and into the hole.

![Tilt Maze on Android, in the light theme on the left and the dark theme on the right](images/tiltmaze.png)

## How to play

The objective is to tilt the device back and forth so that the red marble navigates through the maze and rolls down the hole. (The marble must be entirely within the hole to fall down into it.) The maze then changes for another game.

A different version of this program originally appeared in the book _Programming Windows Phone 7_, published in 2010. That version used XNA for the graphics.

## What's in the sample

- **Accelerometer**: `MainPage.xaml.cs` starts the `Accelerometer` in `OnAppearing`, stops it in `OnDisappearing`, and smooths the readings from the `ReadingChanged` event. If the device has no accelerometer, the page shows a message instead.
- **Physics**: A `Dispatcher.StartTimer` loop moves the marble about 30 times a second, and keeps it inside the maze with the wall segments in `Line2D.cs`.
- **Maze**: `MazeGrid.cs` generates a new maze with the recursive division algorithm. `MainPage.xaml.cs` draws the walls with `BoxView` elements in an `AbsoluteLayout`, and fades to the next maze with `FadeToAsync`.
- **Marble and hole**: A custom `EllipseView` element, which derives from `GraphicsView` and implements `IDrawable`, draws the marble and the hole.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `TiltMaze.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build TiltMaze/TiltMaze.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios` or `net11.0-windows10.0.19041.0`.

## Notes

- **Tilt Maze** runs on iOS, Android, and Windows, but you'll need to run the program on an actual phone, tablet, or supported desktop device rather than a simulator, ideally in Release mode.
- The project doesn't target Mac Catalyst.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes. `MainPage.xaml.cs` picks the wall, marble, and hole colors.
- The app uses the [Alfa Slab One](https://fonts.google.com/specimen/Alfa+Slab+One) and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License). Their license files are in `Resources/Fonts`.

## Learn more

- [Accessing device sensors](https://learn.microsoft.com/dotnet/maui/platform-integration/device/sensors)
- [Graphics](https://learn.microsoft.com/dotnet/maui/user-interface/graphics/)
