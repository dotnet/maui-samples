---
name: .NET MAUI - SafeArea
description: This sample shows how the .NET MAUI SafeAreaEdges property controls the way content meets notches, system bars, and the keyboard.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-safearea
---

# SafeArea

This .NET Multi-platform App UI (.NET MAUI) sample shows how the `SafeAreaEdges` property controls the way content meets notches, the Dynamic Island, status bars, navigation bars, and the software keyboard. Each demo page paints the space that `SafeAreaEdges` keeps clear in amber, so you can see exactly where the safe area insets are.

![The All demo on iOS in the light theme, with amber insets above and below the content, and the None demo on Android in the dark theme, with the content running behind the system bars](images/safearea-hero.png)

## What's in the sample

`SafeAreaEdges` sets which safe area insets a page, layout, `ContentView`, `Border`, or `ScrollView` avoids. Set it to `None`, `SoftInput`, `Container`, `Default`, or `All` for every edge, or give each edge its own value, such as `"Container, Container, Container, SoftInput"`. The home page opens one demo for each value:

- **Edge to edge**: `SafeAreaEdges="None"` lets content extend behind the system bars, notch, and keyboard.
- **Respect all safe areas**: `SafeAreaEdges="All"` keeps content clear of the system bars, notch, and keyboard.
- **Keyboard-aware layout**: `SafeAreaEdges="SoftInput"` lets content run under the system bars, but keeps it above the keyboard.
- **Platform default**: `SafeAreaEdges="Default"` uses the default behavior for the control type.
- **Container**: `SafeAreaEdges="Container"` keeps content clear of the system bars and notch, but not the keyboard.

On the demo pages, amber shows a safe area inset, and blue bands mark the first and last rows of the content. Tap the text box on a demo to see how it handles the keyboard.

![The SoftInput demo on iOS in the light theme, with the message box above the keyboard, and the Container demo on Android in the dark theme, with the keyboard covering the message box](images/safearea-keyboard-hero.png)

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `SafeAreaDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build SafeAreaDemos/SafeAreaDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Notes

- Use a device or emulator with a notch or Dynamic Island, and try landscape, to see the insets on every edge.
- On Android, the app sets `WindowSoftInputModeAdjust` to `Resize` in `App.xaml`. With the default `Pan` mode, Android slides the whole window up when the keyboard opens, so every demo would handle the keyboard the same way.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs. The `InsetPage`, `ContentArea`, and `EdgeBand` styles color the safe area demos.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [Safe area layout](https://learn.microsoft.com/dotnet/maui/user-interface/safe-area)
- [Soft keyboard input mode on Android](https://learn.microsoft.com/dotnet/maui/android/platform-specifics/soft-keyboard-input-mode)
