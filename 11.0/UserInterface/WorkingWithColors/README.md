---
name: .NET MAUI - Working with Colors
description: "Working with the Colors enumeration in .NET MAUI (UI)"
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: workingwithcolors
---

# Working with Colors in .NET MAUI

This .NET Multi-platform App UI (.NET MAUI) sample shows the ways to create and use colors with the `Color` class, in C# and in XAML.

![The home page and demo pages on iOS, in the light theme on the left and the dark theme on the right](images/workingwithcolors.png)

## What's in the sample

- **Colors in C#**: Colors built from the `Colors` class, `Color.FromRgb`, `FromRgba`, `FromHsla`, and `FromArgb`, and from app resources, each shown as a tile with the code that created it.
- **Colors in XAML**: Named colors, hex strings, and `ResourceDictionary` colors on buttons and swatches.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `WorkingWithColors.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build WorkingWithColors/WorkingWithColors.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs. The demonstrated colors keep the same values in both themes.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [Colors](https://learn.microsoft.com/dotnet/maui/user-interface/graphics/colors)
