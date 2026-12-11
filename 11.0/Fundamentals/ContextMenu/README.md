---
name: .NET MAUI - Context Menus
description: This sample demonstrates creating context menus using a MenuFlyout.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: fundamentals-contextmenu
---

# Context menus

This sample shows how to add a context menu to a .NET Multi-platform App UI (.NET MAUI) control with `FlyoutBase.ContextFlyout` and a `MenuFlyout`.

![The comment page on iOS and Android, in the light theme on the left and the dark theme on the right](images/contextmenu.png)

## What's in the sample

The app has one page, where you add a comment:

- **Context menu**: Right-click the comment `Editor` to open a `MenuFlyout`. Its `MenuFlyoutItem` items increase or decrease the font size, or clear the text, and each one has a `FontImageSource` icon.
- **Tooltip**: The Save button sets `ToolTipProperties.Text`, so it shows a tooltip when you hover over it.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `ContextMenuSample.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build ContextMenuSample/ContextMenuSample.csproj -t:Run -f net11.0-maccatalyst
   ```

   On Windows, use `net11.0-windows10.0.19041.0`. The app also runs on Android and iOS, but context menus only appear on Windows and Mac Catalyst.

## Notes

- Context menus appear on Windows and Mac Catalyst.
- Menu item icons show on Windows only.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [Display a context menu in a .NET MAUI desktop app](https://learn.microsoft.com/dotnet/maui/user-interface/context-menu)
- [Display tooltips](https://learn.microsoft.com/dotnet/maui/user-interface/tooltips)
