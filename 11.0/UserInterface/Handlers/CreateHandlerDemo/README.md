---
name: .NET MAUI - Create a handler
description: This sample demonstrates how to create a .NET MAUI handler that implements a video player.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-createhandler
---

# Create a handler

This sample builds a cross-platform `Video` control and a handler that maps it to the native video player on Android, iOS, Mac Catalyst, and Windows. The demos play videos from a URL, an app resource, and the device's video library, and set the video by selecting or binding a `CollectionView` item. Two pages replace the platform's playback controls with custom Play, Pause, and Stop buttons and a custom position slider. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/createhandlerdemo-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/createhandlerdemo-light.png">
  <img alt="The home page and video demo pages on iOS and Android" src="images/createhandlerdemo-light.png">
</picture>

For more information about this sample, see [Create a custom control using handlers](https://learn.microsoft.com/dotnet/maui/user-interface/handlers/create).

## Notes

- The web video demos stream from archive.org, so they need an internet connection.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
