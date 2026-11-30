---
name: .NET MAUI - LongPressGesture
description: "This sample demonstrates using the LongPressGestureRecognizer class to implement long press gesture recognition in .NET MAUI 11."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: gestures-longpressgesture
---

# Long press gesture

.NET Multi-platform App UI (.NET MAUI) 11 adds `LongPressGestureRecognizer`, which detects when the user presses and holds a view. This sample covers every part of it, one demo page each.

The demos show a command and the `LongPressed` and `LongPressing` events, three `MinimumPressDuration` values, a log of gesture states and the `State` property, and `GetPosition` with a marker where you pressed. They also show tap and long press on the same image, and a two-finger long press with `NumberOfTouchesRequired`. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/longpressgesture-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/longpressgesture-light.png">
  <img alt="The home page and long press demo pages on iOS and Android" src="images/longpressgesture-light.png">
</picture>

For more information about this sample, see [Recognize a long press gesture](https://learn.microsoft.com/dotnet/maui/fundamentals/gestures/long-press).

## Notes

- The two-finger demo (`NumberOfTouchesRequired`) works on iOS and Mac Catalyst only.
- Android ignores `MinimumPressDuration` and `AllowableMovement`, and its `LongPressing` event reports only `Completed`.
- The full `Started`, `Running`, `Completed`, and `Canceled` sequence is available on iOS and Mac Catalyst.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs. `Resources/Styles/DemoStyles.xaml` adds the sample's own chips, tiles, and readouts.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
