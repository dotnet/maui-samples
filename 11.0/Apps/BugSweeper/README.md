---
name: .NET MAUI - BugSweeper
description: A .NET MAUI version of the classic minesweeper game, built with an AbsoluteLayout board, tap gestures, and animations.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: apps-bugsweeper
---

# BugSweeper

BugSweeper is a familiar game with a new twist, written with .NET Multi-platform App UI (.NET MAUI). Ten bugs are hidden in a 9-by-9 garden of grass tiles. To win, find and flag all ten bugs.

![BugSweeper on iOS: a game in progress, a won game, and a lost game, in the light theme on the left and the dark theme on the right](images/bugsweeper.png)

## How to play

Begin playing by double-tapping any tile. That first double tap is always safe. Thereafter, numbers indicate the number of surrounding tiles with bugs. If you know that a tile has a bug, flag it (or unflag it) with a single tap. Avoid double-tapping a tile with a bug!

## What's in the sample

- **Board**: `Board.cs` derives from `AbsoluteLayout` and positions the 81 tiles with `AbsoluteLayout.SetLayoutBounds`.
- **Tiles**: `Tile.cs` flags a tile with a single-tap `TapGestureRecognizer`. On Android, iOS, and Mac Catalyst, a second recognizer with `NumberOfTapsRequired` set to 2 digs. On Windows, the single-tap handler detects the double tap itself.
- **Timer**: `MainPage.xaml.cs` updates the game clock with `Dispatcher.StartTimer`.
- **Animations**: The win and lose messages use `RotateToAsync` and `ScaleToAsync` with easing functions.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `BugSweeper.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build BugSweeper/BugSweeper.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes. `Tile.cs` picks the grass and soil colors for each tile.
- The app uses the [Titan One](https://fonts.google.com/specimen/Titan+One) and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License). Their license files are in `Resources/Fonts`.
- The ladybug, flag, and stopwatch are [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License, see `Resources/Images/FluentEmoji-LICENSE.txt`).

## Learn more

- [AbsoluteLayout](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/absolutelayout)
- [Recognize a tap gesture](https://learn.microsoft.com/dotnet/maui/fundamentals/gestures/tap)
- [Basic animation](https://learn.microsoft.com/dotnet/maui/user-interface/animation/basic)
