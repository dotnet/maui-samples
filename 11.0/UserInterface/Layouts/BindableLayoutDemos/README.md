---
name: .NET MAUI - BindableLayout
description: This sample demonstrates binding a layout class to a collection of items, and setting the appearance of each item with a DataTemplate.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-bindablelayout
---

# BindableLayout

This sample demonstrates how to use the .NET Multi-platform App UI (.NET MAUI) `BindableLayout`, which enables any layout class that derives from the `Layout` class to generate its content by binding to a collection of items, with the option to set the appearance of each item with a `DataTemplate`.

![The home page, the profile page, and the empty view pages on iOS and Android, in the light theme on the left and the dark theme on the right](images/bindablelayout.png)

## What's in the sample

A profile screen is the example. One page shows the items, and the other pages show what to display when there's no data:

- **Profile**: `BindableLayout.ItemTemplate` for followers, and `BindableLayout.ItemTemplateSelector` for favorite technologies.
- **Empty view string**: `BindableLayout.EmptyView` set to a string, shown because the collection is `null`.
- **Load data later**: `BindableLayout.EmptyView` shown until the page loads the achievements, two seconds after it appears.
- **Empty view with views**: `BindableLayout.EmptyView` set to a layout with two labels.
- **Empty view template**: `BindableLayout.EmptyViewTemplate` set to a `DataTemplate` that binds to the user name.
- **Template selector**: A `DataTemplateSelector` that picks the `BindableLayout.EmptyViewTemplate` from a check box value.
- **Swap the empty view**: `BindableLayout.SetEmptyView` swaps the empty view at runtime when you toggle a switch.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `BindableLayoutDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build BindableLayoutDemos/BindableLayoutDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`. Inter Italic is included for the empty view text.
- The images are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Emoji` with their license file, so the sample works offline.

## Learn more

- [.NET MAUI BindableLayout](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/bindablelayout)
- [.NET MAUI layouts](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/)
