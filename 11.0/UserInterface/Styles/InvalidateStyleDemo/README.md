---
name: .NET MAUI - InvalidateStyle Demo
description: "Demonstrates InvalidateStyle() and VisualStateManager.InvalidateVisualStates() for dynamically reapplying styles at runtime in .NET MAUI 11."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-styles-invalidatestyle
---

# InvalidateStyle Demo

This .NET Multi-platform App UI (.NET MAUI) 11 sample shows two APIs that reapply styles after you change them at runtime: `InvalidateStyle()` and `VisualStateManager.InvalidateVisualStates()`.

![The InvalidateStyle demo page on iOS, in the light theme on the left and the dark theme on the right](images/invalidatestyledemo.png)

## What's in the sample

- **InvalidateStyle()**: Tap **Change Style** to change the setters of a button's `Style` and call `StyleableElement.InvalidateStyle()`, new in .NET 11. The button switches between a blue look with font size 18 and an orange look with font size 24.
- **InvalidateVisualStates()**: Tap **Change Visual State Colors** to change the setters of a label's `Normal` and `PointerOver` visual states and call `VisualStateManager.InvalidateVisualStates(VisualElement)`, new in .NET 11. The label switches from violet to amber.

Both APIs are in the `Microsoft.Maui.Controls` namespace.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Run the app from the sample folder:

   ```bash
   dotnet build InvalidateStyleDemo.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Notes

- The `PointerOver` state applies only while a mouse or trackpad pointer hovers over the label (Mac Catalyst, Windows, or an iPad with a trackpad). On a phone, the `Normal` state shows the change.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [Invalidate and reapply a style](https://learn.microsoft.com/dotnet/maui/user-interface/styles/xaml#invalidate-and-reapply-a-style)
- [Invalidate and reapply visual states](https://learn.microsoft.com/dotnet/maui/user-interface/visual-states#invalidate-and-reapply-visual-states)
- [dotnet/maui#34723](https://github.com/dotnet/maui/pull/34723), the pull request that added these APIs
