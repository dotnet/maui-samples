---
name: .NET MAUI - CollectionView
description: This sample demonstrates how to use the .NET MAUI CollectionView.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-collectionview
---

# CollectionView

The .NET Multi-platform App UI (.NET MAUI) `CollectionView` presents lists of data with different layout specifications, and is a more flexible and performant alternative to `ListView`. This sample shows how to use `CollectionView`, one focused demo page each.

![The home page, vertical grid, and grouped list on iOS and Android, in the light theme on the left and the dark theme on the right](images/home.png)

## What's in the sample

The home page groups the demos by category, and you can search or filter them. Each demo page names the API it uses, then shows the `CollectionView` in a card, in light and dark themes.

- **Layout**: Vertical and horizontal lists and grids of strings and of `DataTemplate` items, a `DataTemplateSelector`, and a right-to-left layout with `FlowDirection`.
- **Spacing**: `ItemSpacing` in lists, and `HorizontalItemSpacing` and `VerticalItemSpacing` in grids.
- **Sizing**: Items that size to their own content, and an item that resizes at runtime.
- **Selection**: Single and multiple selection, pre-selected items, and a selection color set with the `Selected` visual state.
- **Empty view**: An `EmptyView` string for a null `ItemsSource`, while data loads, and when a filter matches nothing, a layout of views as the `EmptyView`, an `EmptyViewTemplate`, an empty view template selector, and swapping the `EmptyView` at runtime.
- **Grouping**: Grouped lists with and without templates, group headers and footers, empty groups, and groups of items with different heights.
- **Pull to refresh**: A `RefreshView` around a vertical list and around a horizontal grid.
- **Headers and footers**: `Header` and `Footer` set to strings and to views, `HeaderTemplate` and `FooterTemplate`, and header and footer views in a horizontal grid.
- **Scrolling**: `ScrollTo` by index and by item, in flat and grouped data, snap points, `ItemsUpdatingScrollMode`, and incremental loading.
- **Swipe**: A `SwipeView` reveals **Favorite** and **Delete** items when you swipe left, and a `ContextFlyout` offers the same commands when you right-click on Mac Catalyst and Windows.

The pages are under [CollectionViewDemos/Views](CollectionViewDemos/Views).

![The multiple selection, grouped list, empty view, and swipe pages, in the light theme on the left and the dark theme on the right](images/demo-pages.png)

## Coming from ListViewDemos

`ListView` is deprecated in .NET MAUI, so the .NET 11 samples no longer include ListViewDemos. This sample covers the same scenarios with `CollectionView`. The original sample remains in [10.0/UserInterface/Views/ListViewDemos](../../../../10.0/UserInterface/Views/ListViewDemos) for reference.

| ListViewDemos page | CollectionViewDemos equivalent |
|---|---|
| TextListPage | Layout/VerticalListTextPage |
| VerticalListPage | Layout/VerticalListPage |
| DataTemplateSelectorPage | Layout/VerticalListDataTemplateSelectorPage |
| SelectionPage | Selection/VerticalListSingleSelectionPage and the other Selection pages |
| RuntimeItemSizingPage (`ViewCell.ForceUpdateSize`) | Sizing/VerticalListDynamicSizeItemsPage |
| GroupingPage | Grouping/VerticalListGroupingPage |
| ContextMenuItemsPage (`ViewCell.ContextActions`) | Swipe/VerticalListSwipeContextItemsPage: `SwipeView` on touch platforms, `FlyoutBase.ContextFlyout` for right-click on Mac Catalyst and Windows |
| PullToRefreshPage | PullToRefresh/VerticalListPullToRefreshPage (`RefreshView`) |
| RightToLeftListPage | Layout/VerticalListRTLPage |
| ScrollByItemPage | Scrolling/ScrollToByObjectPage |
| ScrollByItemWithGroupingPage | Scrolling/ScrollToByObjectWithGroupingPage |
| TextHeaderFooterPage | HeadersAndFooters/VerticalListHeaderFooterStringPage |
| ViewHeaderFooterPage | HeadersAndFooters/VerticalListHeaderFooterViewPage |
| TemplatedHeaderFooterPage | HeadersAndFooters/VerticalListHeaderFooterDataTemplatePage |

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `CollectionViewDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build CollectionViewDemos/CollectionViewDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the `CollectionView` it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, `ListSurface`, and `GroupHeader` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The animal images are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Animals` with their license file, so the sample works offline.

## Learn more

- [CollectionView](https://learn.microsoft.com/dotnet/maui/user-interface/controls/collectionview/)
