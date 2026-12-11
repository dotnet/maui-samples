---
name: .NET MAUI - Picker dialog customization
description: This sample shows how to customize the Picker dialog colors on each platform with a custom handler and AppThemeBinding.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-pickerdemo
---

# Picker dialog customization

This .NET Multi-platform App UI (.NET MAUI) sample shows how to extend the `Picker` with a custom handler. `CustomPicker` adds `DialogBackgroundColor`, `DialogTextColor`, and `SelectedTextColor` properties, and `CustomPickerHandler` applies them to the native list on each platform.

![The picker dialog colors page on iOS, in the light theme on the left and the dark theme on the right](images/pickerdemo.png)

## What's in the sample

- **Custom picker**: Tap the picker to choose a country and see the colored list. `Control/CustomPicker.cs` derives from `Picker` and adds the `DialogBackgroundColor`, `DialogTextColor`, and `SelectedTextColor` bindable properties.
- **Custom handler**: `CustomPickerHandler` applies the colors to the native list, with platform code in `Handlers/CustomPickerHandler.Android.cs`, `Handlers/CustomPickerHandler.iOS.cs`, and `Handlers/CustomPickerHandler.Windows.cs`. `MauiProgram.cs` registers it with `AddHandler<CustomPicker, CustomPickerHandler>`.
- **Theme switch**: Switch between the light and dark themes. The colors are set with `AppThemeBinding`, so the dialog follows the theme.

## How the handler works

- **Android**: colors the `AlertDialog` window, and gives each list row a `ColorStateList` so the checked item uses the selected color.
- **iOS**: colors the `UIPickerView` and uses a custom delegate to color the selected row.
- **Mac Catalyst**: finds the presented `UIAlertController` and colors its embedded `UIPickerView`.
- **Windows**: styles the `ComboBox` items through `ComboBox.Resources`.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `PickerDemo.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build PickerDemo.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License), [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0), and [Fluent System Icons](https://github.com/microsoft/fluentui-system-icons) (MIT License) for the theme switch. Their license files are in `Resources/Fonts`.

## Learn more

- [Picker](https://learn.microsoft.com/dotnet/maui/user-interface/controls/picker)
- [Customize controls with handlers](https://learn.microsoft.com/dotnet/maui/user-interface/handlers/customize)
