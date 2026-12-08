---
name: .NET MAUI - Shell Mixed Navigation
description: "This sample demonstrates how to use Shell with both tabs and a flyout, and navigate between its pages of information (navigation)."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-shellmixed
---

# Shell Mixed Navigation

This .NET Multi-platform App UI (.NET MAUI) sample shows how to use `Shell` with both tabs and a flyout, and navigate between its pages of information.

![The open Shell flyout with four items, and MainPage inside the tabbed Flyout Two item showing the FlyoutItem, Tab, and ShellContent it belongs to, on iOS and Android, in the light theme on the left and the dark theme on the right](images/shellmixedsample.png)

## What's in the sample

- **Flyout items**: `AppShell` mixes flyout and tab navigation. The "Flyout One", "Flyout Three", and "Flyout Four" `FlyoutItem` objects each show a single page.
- **Tabs in a flyout item**: The "Flyout Two" `FlyoutItem` contains four `Tab` objects, Tab 1 to Tab 4, so it shows a tab bar.
- **Flyout header and item template**: `Shell.FlyoutHeader` shows the `FlyoutHeader` control, and `Shell.ItemTemplate` shows each item's Material Icons Round glyph and title.
- **MainPage**: Every page is a `MainPage` that shows where it lives in the Shell visual hierarchy (FlyoutItem, Tab, and ShellContent, with its route), and keeps the template's counter button.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `ShellMixedSample.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build ShellMixedSample/ShellMixedSample.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so the pages contain little more than the navigation they demonstrate:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, including `Shell`, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into. It also defines the `IconOne` to `IconFour` flyout icons, and the styles that the `Shell.ItemTemplate` in `AppShell.xaml` uses. The template shows each flyout icon glyph in a `Label`, and highlights the current item with triggers on the `IsChecked` property that Shell sets.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`, and the glyphs are listed in `Resources/Styles/MaterialIcons.cs`. The tab icons (`tab_one.svg` to `tab_four.svg`) are monochrome Material Icons Round SVGs, which .NET MAUI converts to PNG images at build time, so the tab bar can tint them for the selected and unselected states.

## Learn more

- [Shell](https://learn.microsoft.com/dotnet/maui/fundamentals/shell)
- [Shell flyout](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/flyout)
- [Shell tabs](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/tabs)
