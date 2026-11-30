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

This sample shows two .NET MAUI 11 APIs that reapply styles after you change them at runtime. Tap **Change Style** to change the setters of a button's `Style` and call `InvalidateStyle()`: the button switches between a blue look with font size 18 and an orange look with font size 24.

Tap **Change Visual State Colors** to change the setters of a label's Normal and PointerOver visual states and call `VisualStateManager.InvalidateVisualStates()`, so the label switches from violet to amber. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/invalidatestyledemo-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/invalidatestyledemo-light.png">
  <img alt="The InvalidateStyle demo page on iOS and Android" src="images/invalidatestyledemo-light.png">
</picture>

For more information about this sample, see [Invalidate and reapply a style](https://learn.microsoft.com/dotnet/maui/user-interface/styles/xaml#invalidate-and-reapply-a-style) and [Invalidate and reapply visual states](https://learn.microsoft.com/dotnet/maui/user-interface/visual-states#invalidate-and-reapply-visual-states).

## APIs

| API | Namespace | Since |
|-----|-----------|-------|
| `StyleableElement.InvalidateStyle()` | `Microsoft.Maui.Controls` | .NET 11 |
| `VisualStateManager.InvalidateVisualStates(VisualElement)` | `Microsoft.Maui.Controls` | .NET 11 |

## Notes

- The PointerOver state applies only while a mouse or trackpad pointer hovers over the label (Mac Catalyst, Windows, or an iPad with a trackpad). On a phone, the Normal state shows the change.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Reference

- [dotnet/maui#34723](https://github.com/dotnet/maui/pull/34723)
