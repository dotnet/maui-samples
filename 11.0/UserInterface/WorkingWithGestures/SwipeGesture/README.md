---
name: .NET MAUI - SwipeGesture
description: "This sample demonstrates how to use the SwipeGestureRecognizer class to recognize swipe gestures in .NET MAUI."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: gestures-swipegesture
---

# SwipeGesture

This sample shows how to recognize swipe gestures in .NET Multi-platform App UI (.NET MAUI) with `SwipeGestureRecognizer`. Swipe the tile left, right, up, or down, and the page shows the direction you swiped.

Each demo has a XAML and a C# version: handling the `Swiped` event, binding each recognizer's `Command` and `CommandParameter` to a view model, and a reusable `SwipeContainer` that wraps any view. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/swipegesture-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/swipegesture-light.png">
  <img alt="The home page and swipe demo pages on iOS and Android" src="images/swipegesture-light.png">
</picture>

For more information about this sample, see [Recognize a swipe gesture](https://learn.microsoft.com/dotnet/maui/fundamentals/gestures/swipe).

## Notes

- On iOS 26 and later, a swipe right can start the system back gesture on the demo pages. Let go early to stay on the page.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
