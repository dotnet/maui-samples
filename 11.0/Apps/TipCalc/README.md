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

TipCalc is based on an existing iOS and Android sample but has been completely rewritten for .NET MAUI using XAML and data binding. It builds for iOS, Android, Windows, and Mac Catalyst. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/tipcalc-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/tipcalc-light.png">
  <img alt="TipCalc on iOS, before and after entering a bill" src="images/tipcalc-light.png">
</picture>

TipCalc lets you type in a food-and-drink subtotal and a post-tax total from your restaurant bill and then select a tip percentage. It applies the percentage to the food-and-drink subtotal and adds the result to the post-tax total, rounded to the nearest quarter.

The calculations are handled in a *TipCalcModel* class, and the entire user interface is realized in XAML in the TipCalcPage.xaml file. Two data-binding value converters help massage the data between the data model and the XAML file.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes. The torn edge of the check is a `Path`.
- The app uses the [Lobster](https://fonts.google.com/specimen/Lobster), [Courier Prime](https://fonts.google.com/specimen/Courier+Prime), and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License). Their license files are in `Resources/Fonts`.
- The plate is [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License, see `Resources/Images/FluentEmoji-LICENSE.txt`).
