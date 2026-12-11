---
name: .NET MAUI - Game of Life
description: This is an implementation of the Game of Life for .NET MAUI. Life is a cellular automaton invented by mathematician John Conway in 1970.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: apps-gameoflife
---

# Game of Life

This is an implementation of the Game of Life for .NET Multi-platform App UI (.NET MAUI), built with an `AbsoluteLayout` of tappable `BoxView` cells and a dispatcher timer. Life is a cellular automaton invented by mathematician John Conway in 1970 and popularized in *Scientific American*.

![Game of Life on iOS: a starting population, the population running, and the About page, in the light theme on the left and the dark theme on the right](images/gameoflife.png)

## How to play

Tap cells to make them "alive". A clustered population of live cells works the best. Then press the **Run!** button. Rules are applied to the live cells to generate successive populations. A population might grow, or shrink, or stagnate, or disappear.

For more information about the Game of Life, see the Wikipedia article [Conway's Game of Life](https://en.wikipedia.org/wiki/Conway's_Game_of_Life).

## What's in the sample

- **Culture plate**: `MainPage.xaml.cs` fills an `AbsoluteLayout` with `GameCell` views, and recalculates the number of cells in its `SizeChanged` handler.
- **Cells**: `GameCell.cs` derives from `BoxView` and toggles a cell with a `TapGestureRecognizer`.
- **Generations**: `GameGrid.cs` applies the rules, and `Dispatcher.StartTimer` computes a new generation every 250 milliseconds.
- **About page**: `AboutPage` opens with `PushModalAsync`, and tapping its Wikipedia link opens the article with `Launcher.OpenAsync`.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `GameOfLife.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build GameOfLife/GameOfLife.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes. `GameCell.cs` picks the color of live and dead cells.
- The app uses the [Space Mono](https://fonts.google.com/specimen/Space+Mono) and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License). Their license files are in `Resources/Fonts`.
- The microbe is [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License, see `Resources/Images/FluentEmoji-LICENSE.txt`).

## Learn more

- [AbsoluteLayout](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/absolutelayout)
- [Recognize a tap gesture](https://learn.microsoft.com/dotnet/maui/fundamentals/gestures/tap)
- [Launcher](https://learn.microsoft.com/dotnet/maui/platform-integration/appmodel/launcher)
