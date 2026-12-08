---
name: .NET MAUI - Native embedding
description: This sample demonstrates how to embed a .NET MAUI UI in a .NET Android, .NET iOS, .NET Mac Catalyst, and WinUI app.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: platformintegration-nativeembedding
---

# Native embedding

Native embedding enables any .NET Multi-platform App UI (.NET MAUI) control that derives from `Element` to be consumed in .NET Android, .NET iOS, .NET Mac Catalyst, and WinUI native apps. This sample embeds one .NET MAUI view, `MyMauiContent`, below a native button in each native app.

![The .NET MAUI card embedded in the native iOS and Android apps, in the light theme on the left and the dark theme on the right](images/nativeembedding.png)

## What's in the sample

Typically, a .NET MAUI app includes pages that contain layouts, such as `Grid`, and layouts that contain views, such as `Button`. Pages, layouts, and views all derive from `Element`. In this sample, tap the .NET MAUI button or the rocket to count clicks, and tap the native button to spin the rocket from native code.

- **NativeEmbeddingDemo**: The .NET MAUI UI for your native apps, with its styles, fonts, and images.
- **NativeEmbeddingDemo.Droid**: The native app project for Android.
- **NativeEmbeddingDemo.iOS**: The native app project for iOS.
- **NativeEmbeddingDemo.MacCatalyst**: The native app project for Mac Catalyst.
- **NativeEmbeddingDemo.WinUI**: The native app project for WinUI.
- **TestHarnessApp**: A test app that can be used to test .NET MAUI UI without having to launch the native apps. This enables you to iterate faster on your .NET MAUI UI by using XAML hot reload.

## How it works

The process for consuming a .NET MAUI control in a native app is as follows:

1. Create a .NET MAUI class library that contains your .NET MAUI UI, its resources, and a `MauiProgram` class that calls `UseMauiEmbeddedApp`.
1. Create a native app and enable .NET MAUI support in it.
1. Build the `MauiApp` and create a .NET MAUI context with `CreateEmbeddedWindowContext`.
1. Create the .NET MAUI UI and convert it to the appropriate native type with the `ToPlatformEmbedded` extension method.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `NativeEmbeddingDemo.sln` in Visual Studio or Visual Studio Code, or run a native app from the sample folder:

   ```bash
   dotnet build NativeEmbeddingDemo.Droid/NativeEmbeddingDemo.Droid.csproj -t:Run -f net11.0-android
   ```

   For iOS and Mac Catalyst, run `NativeEmbeddingDemo.iOS/NativeEmbeddingDemo.iOS.csproj` with `net11.0-ios`, or `NativeEmbeddingDemo.MacCatalyst/NativeEmbeddingDemo.MacCatalyst.csproj` with `net11.0-maccatalyst`. For Windows, set `NativeEmbeddingDemo.WinUI` as the startup project in Visual Studio.

You must disable hot reload in Visual Studio to run the native app projects, or run them without debugging.

## Styling and assets

The .NET MAUI UI uses the shared .NET MAUI samples design system, so it follows the device's light or dark theme:

- `NativeEmbeddingDemo/Resources/Styles/Colors.xaml` and `Styles.xaml` define the color tokens and styles. Each has a code-behind file so the native apps can load them from the class library.
- The [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0) are bundled in `NativeEmbeddingDemo/Resources/Fonts` with their license files. The native apps get the fonts and images from the class library, and `MauiProgram.CreateMauiApp` registers the fonts.

## Learn more

- [Native embedding](https://learn.microsoft.com/dotnet/maui/platform-integration/native-embedding)
