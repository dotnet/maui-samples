---
name: .NET MAUI - Behaviors
description: This sample demonstrates creating and consuming attached behaviors and .NET MAUI behaviors.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: fundamentals-behaviors
---

# Behaviors

.NET Multi-platform App UI (.NET MAUI) behaviors let you add functionality to user interface controls without having to subclass them. Instead, the functionality is implemented in a behavior class and attached to the control as if it was part of the control itself.

This sample shows the three kinds of behaviors. An attached behavior and a `Behavior<Entry>` validate numeric input, including one that a style adds. An `EventToCommandBehavior` turns a `CollectionView`'s `SelectionChanged` event into a command, and a `PlatformBehavior` tints an image with native APIs. Most demos have a XAML page and an equivalent C# page.

![The home page, numeric validation, event to command, and platform behavior pages on iOS and Android, in the light theme on the left and the dark theme on the right](images/behaviors.png)

For more information about this sample, see [.NET MAUI behaviors](https://learn.microsoft.com/dotnet/maui/fundamentals/behaviors).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
