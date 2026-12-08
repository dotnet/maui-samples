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

**Tilt Maze** is a game for .NET MAUI that uses the cross-platform [`Accelerometer`](https://learn.microsoft.com/dotnet/maui/platform-integration/device/sensors/accelerometer) included in .NET MAUI Essentials. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/tiltmaze-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/tiltmaze-light.png">
  <img alt="Tilt Maze on Android" src="images/tiltmaze-light.png">
</picture>

**Tilt Maze** runs on iOS, Android, and Windows, but you'll need to run the program on an actual phone, tablet, or supported desktop device rather than a simulator, ideally in Release mode. The objective is to tilt the device back and forth so that the red marble navigates through the maze and rolls down the hole. (The marble must be entirely within the hole to fall down into it.) The maze then changes for another game.

A different version of this program originally appeared in the book _Programming Windows Phone 7_, published in 2010. That version used XNA for the graphics. The .NET MAUI version uses a custom `EllipseView` element for the marble and hole, and draws the maze walls using `BoxView` elements.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes. `MainPage.xaml.cs` picks the wall, marble, and hole colors.
- The app uses the [Alfa Slab One](https://fonts.google.com/specimen/Alfa+Slab+One) and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License). Their license files are in `Resources/Fonts`.
