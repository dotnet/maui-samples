---
name: .NET MAUI - ContentView
description: This sample demonstrates how to create a custom, reusable CardView control using the .NET MAUI ContentView.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-contentview
---

# ContentView

The .NET Multi-platform App UI (.NET MAUI) `ContentView` lets you create custom, reusable controls. This sample creates a custom `CardView` control based on `ContentView`, instantiates it in XAML and in code, and uses a `ControlTemplate` to override its layout.

![The home page and the CardView and ControlTemplate demos on iOS and Android, in the light theme on the left and the dark theme on the right](images/home.png)

## What's in the sample

The home page lists the demos by category. Each demo page names the API it uses, then shows the cards.

- **CardView control**: `Controls/CardView.xaml` derives from `ContentView` and defines bindable properties such as `CardTitle`, `CardDescription`, and `IconImageSource`. Its views bind to those properties with data bindings.
- **CardView in XAML**: Cards that set the bindable properties in XAML.
- **CardView in code**: The same cards, created in C# by setting the properties of each `CardView` object.
- **ControlTemplate**: Setting the `ControlTemplate` property replaces the layout of a `CardView` with a compact template. `TemplateBinding` connects the template to the card's bindable properties.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `CardViewDemo.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build CardViewDemo/CardViewDemo.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the `CardView` controls it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into. Because `CardView` properties are bindable, an implicit style in `App.xaml` sets `CardColor` to the surface color of the current theme.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The `user.png` avatar is the 3D Person [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Avatars` with its license file.

## Learn more

- [ContentView](https://learn.microsoft.com/dotnet/maui/user-interface/controls/contentview)
- [Control templates](https://learn.microsoft.com/dotnet/maui/fundamentals/controltemplate)
