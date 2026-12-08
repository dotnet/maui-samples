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

This sample is a variation of the classic 15 puzzle. On the early Mac, the 15 puzzle was called PUZZLE. In early Windows, it was the only sample for Microsoft Pascal for Windows 1.0, where it was called MUZZLE (for "Microsoft Puzzle"). This is the .NET MAUI version. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/wordpuzzle-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/wordpuzzle-light.png">
  <img alt="Word Puzzle on iOS: the solved puzzle, a randomized puzzle, and the win animation" src="images/wordpuzzle-light.png">
</picture>

After pressing the **Randomize** button, just tap a tile to move it into an empty position. You can *tap* any tile in the row or column of the empty position to move one, two, or three tiles at once. Use the numbers in the lower-right corner of each tile as a guide.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes. `GameSquare.cs` draws each tile.
- The app uses the [Archivo Black](https://fonts.google.com/specimen/Archivo+Black) and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License). Their license files are in `Resources/Fonts`.
- The stopwatch is [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License, see `Resources/Images/FluentEmoji-LICENSE.txt`).
