---
name: .NET MAUI - Calculator
description: Calculator application that demonstrates Grid layout, styling, and event handling.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: apps-calculator
---

# Calculator Sample App

This basic calculator, built with .NET Multi-platform App UI (.NET MAUI), demonstrates using the span and spacing features of a `Grid` layout to achieve a familiar interface.

![Calculator Mac application screenshot](images/macos.png "Calculator application screenshot")

## What's in the sample

- **Keypad layout**: `MainPage.xaml` arranges the display and keys in a `Grid` with `RowDefinitions`, `ColumnDefinitions`, `RowSpacing`, and `ColumnSpacing`. The display labels span all four columns with `Grid.ColumnSpan`.
- **Event handling**: Each `Button` handles its `Clicked` event in `MainPage.xaml.cs`, and `Calculator.cs` does the arithmetic.
- **Styling**: `Resources/Styles.xaml` defines the colors and the implicit `Button` style for the keys.

![Calculator iOS application screenshot](images/ios.png "Calculator application screenshot")

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `src/Calculator.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build src/Calculator/Calculator.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Learn more

- [Grid](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/grid)
- [Button](https://learn.microsoft.com/dotnet/maui/user-interface/controls/button)
