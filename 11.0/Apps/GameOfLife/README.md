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

This is an implementation of the Game of Life for .NET Multi-platform App UI (.NET MAUI). Life is a cellular automaton invented by mathematician John Conway in 1970 and popularized in *Scientific American*. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/gameoflife-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/gameoflife-light.png">
  <img alt="Game of Life on iOS: a starting population, the population running, and the About page" src="images/gameoflife-light.png">
</picture>

Tap cells to make them "alive". A clustered population of live cells works the best. Then press the **Run!** button. Rules are applied to the live cells to generate successive populations. A population might grow, or shrink, or stagnate, or disappear.

For more information about the Game of Life, see the Wikipedia article [Conway's Game of Life](https://en.wikipedia.org/wiki/Conway's_Game_of_Life).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes. `GameCell.cs` picks the color of live and dead cells.
- The app uses the [Space Mono](https://fonts.google.com/specimen/Space+Mono) and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License). Their license files are in `Resources/Fonts`.
- The microbe is [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License, see `Resources/Images/FluentEmoji-LICENSE.txt`).
