---
name: .NET MAUI - Word Puzzle
description: "Word Puzzle is a variation of the classic 14-15 puzzle, written using .NET MAUI."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: apps-wordpuzzle
---

# Word Puzzle

Word Puzzle is a variation of the classic 15 puzzle, written with .NET Multi-platform App UI (.NET MAUI). Slide the tiles back into order to spell ".NET MAUI ROCKS", and learn how to position and animate views in an `AbsoluteLayout`.

![Word Puzzle on iOS: the solved puzzle, a randomized puzzle, and the win animation, in the light theme on the left and the dark theme on the right](images/wordpuzzle.png)

## How to play

On the early Mac, the 15 puzzle was called PUZZLE. In early Windows, it was the only sample for Microsoft Pascal for Windows 1.0, where it was called MUZZLE (for "Microsoft Puzzle"). This is the .NET MAUI version.

After pressing the **Randomize** button, just tap a tile to move it into an empty position. You can *tap* any tile in the row or column of the empty position to move one, two, or three tiles at once. Use the numbers in the lower-right corner of each tile as a guide.

## What's in the sample

- **Board**: `MainPage.xaml.cs` places the 15 tiles in an `AbsoluteLayout` with `AbsoluteLayout.SetLayoutBounds`, and resizes them in the outer `StackLayout`'s `SizeChanged` handler. That `StackLayout` switches between vertical and horizontal orientation for portrait and landscape.
- **Tiles**: `GameSquare.cs` derives from `ContentView` and draws each tile as a `Border` with a letter and a number. A `TapGestureRecognizer` with a `Command` moves the tiles.
- **Moves**: `TranslateToAsync` slides the tiles into the empty position. **Randomize** shuffles the board with a burst of fast, random moves.
- **Timer**: `Dispatcher.StartTimer` updates the elapsed time while you play.
- **Win animation**: `ScaleToAsync` and `RotateToAsync` spin each tile to spell "CONGRATULATIONS", and then back again.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `WordPuzzle.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build WordPuzzle/WordPuzzle.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes. `GameSquare.cs` draws each tile.
- The app uses the [Archivo Black](https://fonts.google.com/specimen/Archivo+Black) and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License). Their license files are in `Resources/Fonts`.
- The stopwatch is [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License, see `Resources/Images/FluentEmoji-LICENSE.txt`).

## Learn more

- [AbsoluteLayout](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/absolutelayout)
- [Recognize a tap gesture](https://learn.microsoft.com/dotnet/maui/fundamentals/gestures/tap)
- [Basic animation](https://learn.microsoft.com/dotnet/maui/user-interface/animation/basic)
