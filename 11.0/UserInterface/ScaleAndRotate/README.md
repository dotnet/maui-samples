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

The .NET Multi-platform App UI (.NET MAUI) `Scale`, `ScaleX`, and `ScaleY` properties scale a visual element, and the `Rotation`, `RotationX`, and `RotationY` properties rotate it in 2D or 3D. The `AnchorX` and `AnchorY` properties set the pivot point for these transforms.

![The home page and transform demo pages on iOS, in the light theme on the left and the dark theme on the right](images/scaleandrotate.png)

## What's in the sample

In each demo, sliders are bound to a label's transform properties, and steppers set its `AnchorX` and `AnchorY` from -1 to 2. A dashed outline shows the label's original bounds. One XAML page combines every transform, and C# pages focus on one property each:

- **All transforms**: The `Scale`, `ScaleX`, `ScaleY`, `Rotation`, `RotationX`, `RotationY`, `AnchorX`, and `AnchorY` properties, bound in XAML.
- **Scale**: `Scale` grows or shrinks both axes.
- **Stretch horizontally**: `ScaleX` scales along the x-axis.
- **Stretch vertically**: `ScaleY` scales along the y-axis.
- **Rotate**: `Rotation` turns the view in the plane.
- **Tilt on the x-axis**: `RotationX` rotates the view in 3D.
- **Turn on the y-axis**: `RotationY` rotates the view in 3D.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `ScaleAndRotate.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build ScaleAndRotate/ScaleAndRotate.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [VisualElement](https://learn.microsoft.com/dotnet/api/microsoft.maui.controls.visualelement) API reference
- [Basic animation](https://learn.microsoft.com/dotnet/maui/user-interface/animation/basic), for animating these properties
