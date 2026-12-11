---
name: .NET MAUI - TipCalc
description: TipCalc is based on an existing iOS and Android sample but has been completely rewritten for .NET MAUI using XAML and data-binding.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: tipcalc
---

# TipCalc

TipCalc is based on an existing iOS and Android sample but has been completely rewritten for .NET Multi-platform App UI (.NET MAUI) using XAML and data binding. It builds for iOS, Android, Windows, and Mac Catalyst.

![TipCalc on iOS, before and after entering a bill, in the light theme on the left and the dark theme on the right](images/tipcalc.png)

## How to use

TipCalc lets you type in a food-and-drink subtotal and a post-tax total from your restaurant bill and then select a tip percentage. It applies the percentage to the food-and-drink subtotal and adds the result to the post-tax total, rounded to the nearest quarter.

## What's in the sample

- **Model**: The calculations are handled in a `TipCalcModel` class, which implements `INotifyPropertyChanged`.
- **XAML UI**: The entire user interface is realized in XAML in the `TipCalcPage.xaml` file. It binds `Entry`, `Slider`, and `Label` controls to the model, and formats the tip and total with `StringFormat`.
- **Value converters**: Two data-binding value converters, `DoubleToStringConverter` and `DoubleRoundingConverter`, help massage the data between the data model and the XAML file.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `TipCalc.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build TipCalc/TipCalc.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes. The torn edge of the check is a `Path`.
- The app uses the [Lobster](https://fonts.google.com/specimen/Lobster), [Courier Prime](https://fonts.google.com/specimen/Courier+Prime), and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License). Their license files are in `Resources/Fonts`.
- The plate is [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License, see `Resources/Images/FluentEmoji-LICENSE.txt`).

## Learn more

- [Data binding](https://learn.microsoft.com/dotnet/maui/fundamentals/data-binding/)
- [Binding value converters](https://learn.microsoft.com/dotnet/maui/fundamentals/data-binding/converters)
