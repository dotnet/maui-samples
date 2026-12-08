---
name: .NET MAUI - Custom layouts
description: This sample demonstrates how to create custom layouts in .NET MAUI.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-customlayouts
---

# Custom layouts

A .NET Multi-platform App UI (.NET MAUI) layout is a list of views with rules and properties that define how to arrange those views within a container, such as `Grid`, `AbsoluteLayout`, and `VerticalStackLayout`. This sample shows how to create custom layouts with an `ILayoutManager` implementation, and how to replace the layout manager of an existing layout with an `ILayoutManagerFactory`.

![The home page and the horizontal wrap, cascade, and ZStack layout pages on iOS and Android, in the light theme on the left and the dark theme on the right](images/customlayouts.png)

## What's in the sample

The home page opens each demo. Each page describes what the layout does and shows it in a card, in light and dark themes.

- **Cascade layout**: `CascadeLayout` cascades items from top left to bottom right, similar to using the cascade windows arrangement in an MDI application.
- **Column layout**: `ColumnLayout` is similar to the Xamarin.Forms `*AndExpand` properties. It's a subclass of `VerticalStackLayout`, which adds a `Fill` attached property that can be applied to one or more children of the layout. It uses a custom layout manager that converts the `VerticalStackLayout` into a single-column `Grid` at runtime. Each `VerticalStackLayout` child gets its own row in the `Grid`. The rows are set to a height of `Auto`, but children marked as `Fill` receive a row height of `*` instead.
- **Content column layout**: `ContentColumnLayout` is a custom layout that displays a header, content, and footer. It subclasses `Layout` and implements some extra properties and methods from the `IGridLayout` interface. This enables it to be passed into the `GridLayoutManager` to handle the layout at runtime.
- **Customized grid**: A `Grid` that sets no `RowDefinitions`. The `CustomGridLayoutManager` type adds the rows it needs, and a `CustomLayoutManagerFactory` registered in `MauiProgram.cs` replaces the default layout manager of every `Grid` with it.
- **Horizontal wrap layout**: `HorizontalWrapLayout` works like a horizontal stack layout, except that instead of extending out as far as it needs to the right, it wraps to a new row when it encounters the right edge of its container.
- **ZStack layout**: `ZStackLayout` is a variation of a `StackLayout` that arranges its children on top of each other. All its children are laid out at the origin. The arrangement area's width is determined by the widest child and the height is determined by the tallest child.

## How custom layouts work

The process for creating a custom layout in .NET MAUI involves providing an `ILayoutManager` implementation, and overriding the following methods:

- `Size Measure(double widthConstraint, double heightConstraint)`
- `Size ArrangeChildren(Rect bounds)`

The `Measure` implementation should call measure on each `IView` in the layout, and should return the total size of the layout given the constraints. The `ArrangeChildren` implementation should determine where each `IView` should be placed within the given bounds, and should call `Arrange` on each `IView` with its appropriate bounds. The return value should be the actual size of the layout.

In some situations you may find that you want to change the behavior of an existing layout type without having to create a custom layout. For those scenarios you can create an `ILayoutManagerFactory` and use it to replace the default layout manager type with your own. The `CustomGridLayoutManager` type in the sample demonstrates doing this.

> [!NOTE]
> These layouts are not intended as production-ready layouts.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `CustomLayoutDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build CustomLayoutDemos/CustomLayoutDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The images are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Emoji` with their license file, so the sample works offline.

## Learn more

- [Custom layouts](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/custom)
- [.NET MAUI layouts](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/)
