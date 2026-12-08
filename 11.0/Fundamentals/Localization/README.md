---
name: .NET MAUI - Localization
description: This sample demonstrates how to localize .NET MAUI app strings, images, and app names.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: fundamentals-localization
---

# Localization

Localization is the process of adapting an app to meet the specific language or cultural requirements of a target market. This sample shows how to localize the strings, images, and app name of a .NET Multi-platform App UI (.NET MAUI) app, so it automatically displays translated text based on the culture settings of the device.

![The localized page in English, German, and Japanese on iOS, and the right-to-left settings page on Android, in the light theme on the left and the dark theme on the right](images/localization.png)

## What's in the sample

Change the device language to see the page in German, Spanish, French, Japanese, Chinese, and more.

- **Localized text**: The page's text comes from `.resx` resource files in `Resources/Strings`, through `x:Static` and the generated `AppResources` class.
- **Localized image**: The flag image is localized with each platform's resource folders, in `Platforms/Android/Resources`, `Platforms/iOS/Resources`, `Platforms/MacCatalyst/Resources`, and `Platforms/Windows/Assets/Images`.
- **Localized app name**: The app name is localized for each platform, with Android `Strings.xml` files, iOS and Mac Catalyst `InfoPlist.strings` files, and Windows `Resources.resw` files.
- **Right-to-left layout**: A settings page shows how setting `FlowDirection` to `RightToLeft` mirrors a page.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `LocalizationDemo.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build LocalizationDemo/LocalizationDemo.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [.NET MAUI localization](https://learn.microsoft.com/dotnet/maui/fundamentals/localization)
