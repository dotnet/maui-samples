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

Typically, a .NET Multi-platform App UI (.NET MAUI) app includes pages that contain layouts, such as `Grid`, and layouts that contain views, such as `Button`. Pages, layouts, and views all derive from `Element`. Native embedding enables any .NET MAUI controls that derive from `Element` to be consumed in .NET Android, .NET iOS, .NET Mac Catalyst, and WinUI native apps.

This sample embeds one .NET MAUI view, `MyMauiContent`, below a native button in each native app. Tap the .NET MAUI button or the rocket to count clicks, and tap the native button to spin the rocket from native code. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/nativeembedding-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/nativeembedding-light.png">
  <img alt="The .NET MAUI card embedded in the native iOS and Android apps" src="images/nativeembedding-light.png">
</picture>

The process for consuming a .NET MAUI control in a native app is as follows:

1. Create a .NET MAUI class library that contains your .NET MAUI UI, its resources, and a `MauiProgram` class that calls `UseMauiEmbeddedApp`.
1. Create a native app and enable .NET MAUI support in it.
1. Build the `MauiApp` and create a .NET MAUI context with `CreateEmbeddedWindowContext`.
1. Create the .NET MAUI UI and convert it to the appropriate native type with the `ToPlatformEmbedded` extension method.

This sample contains multiple projects:

- NativeEmbeddingDemo - the .NET MAUI UI for your native apps, with its styles, fonts, and images.
- NativeEmbeddingDemo.Droid - the native app project for Android.
- NativeEmbeddingDemo.iOS - the native app project for iOS.
- NativeEmbeddingDemo.MacCatalyst - the native app project for Mac Catalyst.
- NativeEmbeddingDemo.WinUI - the native app project for WinUI.
- TestHarnessApp - a test app that can be used to test .NET MAUI UI without having to launch the native apps. This enables you to iterate faster on your .NET MAUI UI by using XAML hot reload.

You must disable hot reload in Visual Studio to run the native app projects, or run them without debugging.

For more information about the sample see [Native embedding](https://learn.microsoft.com/dotnet/maui/platform-integration/native-embedding).

## Styling and assets

The .NET MAUI UI uses the shared .NET MAUI samples design system, so it follows the device's light or dark theme:

- `NativeEmbeddingDemo/Resources/Styles/Colors.xaml` and `Styles.xaml` define the color tokens and styles. Each has a code-behind file so the native apps can load them from the class library.
- The [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0) are bundled in `NativeEmbeddingDemo/Resources/Fonts` with their license files. The native apps get the fonts and images from the class library, and `MauiProgram.CreateMauiApp` registers the fonts.
