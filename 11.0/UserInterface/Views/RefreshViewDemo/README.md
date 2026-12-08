---
name: .NET MAUI - RefreshView
description: This sample demonstrates how to use the .NET MAUI RefreshView.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-refreshview
---

# RefreshView

The .NET Multi-platform App UI (.NET MAUI) `RefreshView` is a container control that provides pull to refresh functionality for scrollable content, so its child must be a scrollable control, such as `ScrollView`, `CollectionView`, or `ListView`. This sample shows how to use a `RefreshView` and its refresh `Command`.

![The RefreshView page before and during a refresh on iOS and Android, in the light theme on the left and the dark theme on the right](images/home.png)

## What's in the sample

- **Introduction**: The page opens with a short introduction and the number of items.
- **IsRefreshEnabled**: A `Switch` turns pull to refresh on and off through the `IsRefreshEnabled` property.
- **Pull to refresh**: A `RefreshView` wraps a `ScrollView` of colored items. Pull the items down to run the refresh `Command`, which adds 50 more colors, while `IsRefreshing` shows the refresh indicator.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `RefreshViewDemo.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build RefreshViewDemo/RefreshViewDemo.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so the page contains little more than the `RefreshView` it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Card`, and `ListSurface` that the page opts into. The `RefreshView` sets `RefreshColor` to `Teal` in the light theme and `#2DD4BF` in the dark theme, which overrides the theme color of the implicit `RefreshView` style.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [RefreshView](https://learn.microsoft.com/dotnet/maui/user-interface/controls/refreshview)
