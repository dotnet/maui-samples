---
name: .NET MAUI - ScaleAndRotate
description: The .NET MAUI Scale and Rotation properties allow a program to scale and rotate .NET MAUI visual elements. In addition, the ScaleX and...
page_type: sample
languages:
- csharp
products:
- dotnet-maui
urlFragment: scaleandrotate
---

# ScaleAndRotate

The .NET MAUI `Scale`, `ScaleX`, and `ScaleY` properties scale a visual element, and the `Rotation`, `RotationX`, and `RotationY` properties rotate it in 2D or 3D. The `AnchorX` and `AnchorY` properties set the pivot point for these transforms.

In this sample, sliders are bound to a label's transform properties, and steppers set its `AnchorX` and `AnchorY` from -1 to 2. A dashed outline shows the label's original bounds. One XAML page combines every transform, and C# pages focus on one property each. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/scaleandrotate-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/scaleandrotate-light.png">
  <img alt="The home page and transform demo pages on iOS and Android" src="images/scaleandrotate-light.png">
</picture>

For more information, see the [VisualElement](https://learn.microsoft.com/dotnet/api/microsoft.maui.controls.visualelement) API reference, and [Basic animation](https://learn.microsoft.com/dotnet/maui/user-interface/animation/basic) for animating these properties.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
