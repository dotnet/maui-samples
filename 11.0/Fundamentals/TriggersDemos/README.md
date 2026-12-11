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

.NET Multi-platform App UI (.NET MAUI) triggers allow you to express actions declaratively in XAML that change the appearance of controls based on events or data changes. This sample covers property, data, event, and multi-triggers, enter and exit actions, and state triggers.

![The home page, multi-trigger, data trigger, and state trigger pages on iOS and Android, in the light theme on the left and the dark theme on the right](images/triggers.png)

## What's in the sample

The home page groups the demos into triggers and state triggers:

- **Property trigger**: A `Trigger` on `Entry.IsFocused` sets the field's `BackgroundColor`.
- **Data trigger**: A `DataTrigger` bound to an `Entry`'s `Text.Length` disables the Save button while the `Entry` is empty.
- **Event trigger**: An `EventTrigger` on `TextChanged` runs a `TriggerAction` that turns non-numeric text red.
- **Multi-trigger**: A `MultiTrigger` whose `BindingCondition` objects watch the entries above each button.
- **Enter and exit actions**: `Trigger.EnterActions` and `Trigger.ExitActions` run a `FadeTriggerAction` when a field gains and loses focus.
- **Event trigger in a style**: An `EventTrigger` in an implicit `Button` style runs a pop animation on `Clicked`.
- **State trigger**: Two `StateTrigger` objects bound to view model data pick a `Grid`'s visual state.
- **Adaptive trigger**: An `AdaptiveTrigger` switches a `StackLayout` to horizontal when the window is at least 800 wide.
- **Compare state trigger**: `CompareStateTrigger` objects compare a `CheckBox`'s `IsChecked` value to pick a visual state.
- **Device state trigger**: A `DeviceStateTrigger` sets the page's background color for each platform.
- **Orientation trigger**: An `OrientationStateTrigger` sets the page's background color for portrait and landscape.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `WorkingWithTriggers.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build WorkingWithTriggers/WorkingWithTriggers.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [.NET MAUI triggers](https://learn.microsoft.com/dotnet/maui/fundamentals/triggers)
- [Visual states](https://learn.microsoft.com/dotnet/maui/user-interface/visual-states)
