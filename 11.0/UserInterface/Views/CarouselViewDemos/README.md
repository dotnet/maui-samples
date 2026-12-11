---
name: .NET MAUI - CarouselView
description: This sample demonstrates how to use the .NET MAUI CarouselView.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-carouselview
---

# CarouselView

The .NET Multi-platform App UI (.NET MAUI) `CarouselView` presents data in a scrollable layout, where users swipe to move through a collection of items. This sample shows how to use `CarouselView`, one focused demo page each.

![The home page on iOS and Android, in the light theme on the left and the dark theme on the right](images/home.png)

## What's in the sample

The home page groups the demos by category, and you can search or filter them. Each demo page names the API it uses, then shows the `CarouselView`, in light and dark themes.

- **Layout**: Horizontal and vertical carousels of strings and of `DataTemplate` items, peek items with `PeekAreaInsets`, a `DataTemplateSelector`, and a right-to-left layout with `FlowDirection`.
- **Spacing**: `ItemSpacing` in horizontal and vertical carousels.
- **Sizing**: Tap an image to change its size in code, and the item resizes at runtime.
- **Interaction**: The `CurrentItemChanged` and `PositionChanged` events, the matching commands bound to a view model, setting `CurrentItem` and `Position` from a view model, visual states for the current, previous, and next items, and disabling `Loop`.
- **Indicators**: Show the position with an `IndicatorView`.
- **Empty view**: An `EmptyView` string for a null `ItemsSource`, while data loads, and when a filter matches nothing, a layout of views as the `EmptyView`, an `EmptyViewTemplate`, an empty view template selector, and swapping the `EmptyView` at runtime.
- **Scrolling**: `ScrollTo` by index and by item, `SnapPointsType` and `SnapPointsAlignment`, `ItemsUpdatingScrollMode`, and incremental loading with `RemainingItemsThreshold`.
- **Pull to refresh**: A `RefreshView` around a horizontal carousel and around a vertical carousel.
- **Swipe**: Each item is a `SwipeView`. Swipe an item down to reveal **Favorite**, or up to reveal **Delete**.

The pages are under [CarouselViewDemos/Views](CarouselViewDemos/Views).

![The peek items, IndicatorView, current item and position, and DataTemplateSelector pages, in the light theme on the left and the dark theme on the right](images/demo-pages.png)

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `CarouselViewDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build CarouselViewDemos/CarouselViewDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the `CarouselView` it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, `DemoSurface`, and `ItemCard` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The animal images are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Animals` with their license file, so the sample works offline.

## Learn more

- [CarouselView](https://learn.microsoft.com/dotnet/maui/user-interface/controls/carouselview/)
- [IndicatorView](https://learn.microsoft.com/dotnet/maui/user-interface/controls/indicatorview)
