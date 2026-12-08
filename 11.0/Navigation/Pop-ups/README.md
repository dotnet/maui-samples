---
name: .NET MAUI - WorkingWithPopups
description: "How to use alert and action sheet APIs to ask users questions and guide them through tasks"
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-Pop-ups
---

# WorkingWithPopups

This .NET Multi-platform App UI (.NET MAUI) sample shows how to use the alert, action sheet, and prompt APIs to ask users questions and guide them through tasks.

![The Alerts, ActionSheets, and Prompts tabs with a displayed alert, action sheet, and prompt on iOS and Android, in the light theme on the left and the dark theme on the right](images/pop-ups.png)

## What's in the sample

The app is a `TabbedPage` with one tab per pop-up. Each tab names the overload it uses and shows the answer that the pop-up returns.

- **Alerts**: `DisplayAlertAsync` with a single **OK** button, and with **Yes** and **No** buttons that return a `bool`.
- **ActionSheets**: `DisplayActionSheetAsync` with a cancel button, and with cancel and destroy buttons. It returns the text of the button you choose.
- **Prompts**: `DisplayPromptAsync` asks for your name, and then for the answer to a sum, with an initial value, a maximum length, and a numeric keyboard.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `WorkingWithPopups.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build WorkingWithPopups/WorkingWithPopups.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the buttons that display the pop-ups:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, including the tab bar, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`. The tab icons in `Resources/Images` are Material Icons Round SVG files, which .NET MAUI converts to PNG images at build time.

## Learn more

- [Display pop-ups](https://learn.microsoft.com/dotnet/maui/user-interface/pop-ups)
