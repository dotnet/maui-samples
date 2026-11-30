---
name: .NET MAUI - Drag and Drop Gesture Recognizer
description: "This sample demonstrates how to perform drag and drop gesture recognition in .NET MAUI."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: gestures-draganddropgesture
---

# Drag and Drop Gesture Recognition

.NET Multi-platform App UI (.NET MAUI) lets you drag views, and the data that goes with them, onto drop targets with the `DragGestureRecognizer` and `DropGestureRecognizer` classes.

The demos drag a label's text onto an `Entry`, accept or reject an image drop in `DragOver`, and send text or a custom `Square` object in a `DataPackage`. Each data demo comes in two versions: one uses event handlers and the other uses MVVM commands. To start a drag, long-press an item (or click and hold on a Mac), then move it onto a dashed drop target. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/draganddropgesture-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/draganddropgesture-light.png">
  <img alt="The home page and drag and drop demo pages on iOS and Android" src="images/draganddropgesture-light.png">
</picture>

For more information about this sample, see [Recognize a drag and drop gesture](https://learn.microsoft.com/dotnet/maui/fundamentals/gestures/drag-and-drop).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The monkey and cat images are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License). The license file is in `Resources/Images/Emoji`.
