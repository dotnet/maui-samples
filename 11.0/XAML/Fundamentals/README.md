---
name: .NET MAUI - XAML fundamentals
description: This sample demonstrates .NET MAUI XAML fundamentals.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: xaml-fundamentals
---

# XAML fundamentals

XAML allows you to define user interfaces in .NET Multi-platform App UI (.NET MAUI) apps using markup rather than code. This sample contains the pages from the [XAML fundamentals](https://learn.microsoft.com/dotnet/maui/xaml/fundamentals/get-started) tutorial, plus pages for XAML features that are new in .NET 11.

![The home page and the Shared resources page on iOS, and the Grid and Keypad pages on Android, in the light theme on the left and the dark theme on the right](images/tutorial-pages.png)

## What's in the sample

XAML is never required in a .NET MAUI app, but it's often the preferred and a more succinct approach to building a UI than equivalent code. XAML is particularly well suited for use with the popular MVVM (Model-View-ViewModel) app architecture: XAML defines the View that is linked to ViewModel code through XAML-based data bindings.

The home page groups the pages by the part of the tutorial that explains them:

- **Get started**: Properties as attributes, and event handlers in code-behind.
- **Essential syntax**: Property elements and attached properties, with `Grid` and `AbsoluteLayout`.
- **Markup extensions**: `StaticResource`, `OnPlatform`, and `x:Static`.
- **Data binding basics**: `x:Reference`, binding modes, and a `CollectionView` with a value converter.
- **Data binding and MVVM**: View models, `INotifyPropertyChanged`, and commands.
- **New in .NET 11**: Implicit XAML namespace declarations, C# expressions in XAML, compiled `RelativeSource` ancestor bindings in data templates, `ConverterCulture`, and inline C# with `x:Code`.

> [!NOTE]
> `x:Code` is a preview feature in .NET 11, so `XamlSamples.csproj` sets `EnablePreviewFeatures` to `true`. It also needs .NET MAUI 11.0.20 or later, because earlier versions fail to build any page that uses it (MAUIG1001). The other pages don't need preview features. For details, see [Inline C# with the x:Code directive](https://learn.microsoft.com/dotnet/maui/xaml/xamlc#inline-c-with-the-xcode-directive).

![The Implicit namespaces and Ancestor bindings pages on iOS, and the C# expressions and ConverterCulture pages on Android, in the light theme on the left and the dark theme on the right](images/dotnet-11-pages.png)

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `XamlSamples.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build XamlSamples/XamlSamples.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

Each tutorial page contains the XAML that the tutorial teaches, so you can compare them line by line. The styling lives in resource dictionaries instead:

- `Resources/Styles/DemoPage.xaml` gives every page a control template with a header and a card around the page's content. It also adds spacing and theme colors with implicit styles.
- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the color tokens and the styles that theme every control in light and dark themes.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The grocery images are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Groceries` with their license file.

## Learn more

- [Get started with XAML](https://learn.microsoft.com/dotnet/maui/xaml/fundamentals/get-started)
- [What's new in .NET MAUI for .NET 11](https://learn.microsoft.com/dotnet/maui/whats-new/dotnet-11)
