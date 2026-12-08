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

.NET Multi-platform App UI (.NET MAUI) lets you drag views, and the data that goes with them, onto drop targets with the `DragGestureRecognizer` and `DropGestureRecognizer` classes. This sample shows how to drag text and images, accept or reject a drop, and send your own data with a drag.

![The home page and drag and drop demo pages on iOS, in the light theme on the left and the dark theme on the right](images/draganddropgesture.png)

## What's in the sample

To start a drag, long-press an item (or click and hold on a Mac), then move it onto a dashed drop target. Each data demo comes in two versions: one uses event handlers and the other uses MVVM commands.

- **Drag text**: A `Label`'s text, dropped on an `Entry`.
- **Drag an image**: Accept or reject an image drop in the `DragOver` event by setting `AcceptedOperation`.
- **Text data**: Text set in `DataPackage.Text` in the `DragStarting` event, and read in the `Drop` event.
- **Text data with commands**: The same demo with `DragStartingCommand` and `DropCommand`.
- **Custom data**: A custom `Square` object stored in `DataPackage.Properties` in the `DragStarting` event.
- **Custom data with commands**: A `Square` sent to the view model as a command parameter.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `DragAndDropGesture.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build DragAndDropGesture/DragAndDropGesture.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The monkey and cat images are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License). The license file is in `Resources/Images/Emoji`.

## Learn more

- [Recognize a drag and drop gesture](https://learn.microsoft.com/dotnet/maui/fundamentals/gestures/drag-and-drop)
