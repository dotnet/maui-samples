---
name: .NET MAUI - CheckBox
description: This sample demonstrates how to use a .NET MAUI CheckBox in code, XAML with code-behind, and XAML data-binding scenarios.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-checkbox
---

# CheckBox

The .NET Multi-platform App UI (.NET MAUI) `CheckBox` is a type of button that's either checked, which means on, or empty, which means off. This sample shows how to use a `CheckBox` in code, in XAML with code-behind, and with XAML data binding.

![The home page and the XAML, visual states, and data binding demos on iOS and Android, in the light theme on the left and the dark theme on the right](images/demo-pages.png)

## What's in the sample

The home page lists the demos by category. Each demo page names the API it uses, then shows the check boxes in a card, with a preview of the text they style.

- **CheckBox in XAML**: Each `CheckBox` raises `CheckedChanged`, and the handler adds or removes a font attribute or text decoration. `Color` sets the color of each `CheckBox`.
- **CheckBox in code**: The same page, built in C#.
- **Visual states**: A `Style` sets the `Color` of each `CheckBox` in its `Normal` and `IsChecked` visual states, so it turns from red to green when you check it.
- **Data binding**: A `DataTrigger` binds to the `IsChecked` property of the `CheckBox`, and makes the text bold, italic, and larger with no event handler.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `CheckBoxDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build CheckBoxDemos/CheckBoxDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the check boxes it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into. The visual states demo bases its page style on the keyed `DefaultCheckBox` style.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`. Inter has a separate file for each style, so the implicit `Label` style switches to the bold or italic file when `FontAttributes` changes.

## Learn more

- [CheckBox](https://learn.microsoft.com/dotnet/maui/user-interface/controls/checkbox)
