---
name: .NET MAUI - Tooltips
description: This sample demonstrates creating tooltips that display on hover.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: fundamentals-tooltips
---

# Tooltips

This sample shows how to add tooltips to .NET Multi-platform App UI (.NET MAUI) views by setting the `ToolTipProperties.Text` attached property.

![The tooltips page on iOS and Android, in the light theme on the left and the dark theme on the right](images/tooltips.png)

## What's in the sample

The app has one page. Hover over a view on Windows or Mac Catalyst, or long-press it on Android, to see its tooltip. The text of each tooltip is also shown beneath its view.

- **Image**: An `Image` of the .NET bots with a tooltip.
- **Labels**: Two `Label` views, each with its own tooltip.
- **Button**: A `Button` that counts your clicks, with a tooltip.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `TooltipsSample.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build TooltipsSample/TooltipsSample.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Notes

- Tooltips appear on hover on Windows and Mac Catalyst, and on long-press on Android.
- On iOS, tooltips appear only when the app runs on a Mac with Apple silicon.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [Display tooltips](https://learn.microsoft.com/dotnet/maui/user-interface/tooltips)
