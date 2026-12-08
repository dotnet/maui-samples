---
name: .NET MAUI - Triggers
description: This sample demonstrates the different triggers that are available in .NET MAUI.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: fundamentals-triggers
---

# Triggers

.NET Multi-platform App UI (.NET MAUI) triggers allow you to express actions declaratively in XAML that change the appearance of controls based on events or data changes.

This sample covers property triggers, data triggers, event triggers, multi-triggers, and enter and exit actions. The state trigger demos show `StateTrigger`, `AdaptiveTrigger`, `CompareStateTrigger`, `DeviceStateTrigger`, and `OrientationStateTrigger` changing visual states in response to view model data, window width, the platform, and orientation.

![The home page, multi-trigger, data trigger, and state trigger pages on iOS and Android, in the light theme on the left and the dark theme on the right](images/triggers.png)

For more information about this sample, see [.NET MAUI triggers](https://learn.microsoft.com/dotnet/maui/fundamentals/triggers).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
