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

.NET Multi-platform App UI (.NET MAUI) behaviors let you add functionality to user interface controls without having to subclass them. This sample shows attached behaviors, `Behavior<T>` subclasses, and a `PlatformBehavior` that calls native APIs.

![The home page, numeric validation, event to command, and platform behavior pages on iOS and Android, in the light theme on the left and the dark theme on the right](images/behaviors.png)

## What's in the sample

The functionality is implemented in a behavior class and attached to the control as if it was part of the control itself. Most demos have a XAML page and an equivalent C# page, which you pick on the home page.

- **Attached behavior**: `AttachedNumericValidationBehavior`, a static class with an `AttachBehavior` attached property, validates numeric input in an `Entry`.
- **Numeric validation**: `NumericValidationBehavior`, a `Behavior<Entry>` subclass, turns non-numeric text red.
- **Behavior in a style**: A `Style` adds `NumericValidationStyleBehavior` to an `Entry` with an attached property.
- **Event to command**: `EventToCommandBehavior` turns a `CollectionView`'s `SelectionChanged` event into a command.
- **Platform behavior**: `TintColorBehavior`, a `PlatformBehavior<Image>`, tints the native image view.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `BehaviorsDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build BehaviorsDemos/BehaviorsDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Notes

- `TintColorBehavior` tints the image on Android, iOS, and Mac Catalyst. On Windows, it does nothing.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [.NET MAUI behaviors](https://learn.microsoft.com/dotnet/maui/fundamentals/behaviors)
