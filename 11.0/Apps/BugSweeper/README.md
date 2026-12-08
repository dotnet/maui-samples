---
name: .NET MAUI - BugSweeper
description: An implementation of BugSweeper for .NET MAUI.
page_type: sample
languages:
- csharp
products:
- dotnet-maui
urlFragment: apps-bugsweeper
---

# BugSweeper

This is a familiar game with a new twist. Ten bugs are hidden in a 9-by-9 garden of grass tiles. To win, you must find and flag all ten bugs. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/bugsweeper-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/bugsweeper-light.png">
  <img alt="BugSweeper on iOS: a game in progress, a won game, and a lost game" src="images/bugsweeper-light.png">
</picture>

Begin playing by double tapping any tile. That first double tap is always safe. Thereafter, numbers indicate the number of surrounding tiles with bugs. If you know that a tile has a bug, flag it (or unflag it) with a single tap. Avoid double-tapping a tile with a bug!

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes. `Tile.cs` picks the grass and soil colors for each tile.
- The app uses the [Titan One](https://fonts.google.com/specimen/Titan+One) and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License). Their license files are in `Resources/Fonts`.
- The ladybug, flag, and stopwatch are [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License, see `Resources/Images/FluentEmoji-LICENSE.txt`).
