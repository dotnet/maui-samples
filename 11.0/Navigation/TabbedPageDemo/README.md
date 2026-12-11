---
name: .NET MAUI - TabbedPage with ItemsSource
description: "How to create the pages of a TabbedPage from a collection, with ItemsSource and ItemTemplate (navigation)"
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-tabbedpagedemo
---

# TabbedPage

This .NET Multi-platform App UI (.NET MAUI) sample shows how to use a `TabbedPage` to navigate through a collection of pages. The `TabbedPage` is constructed by assigning a collection to the `ItemsSource` property and assigning a `DataTemplate` to the `ItemTemplate` property to return pages for objects in the collection.

![The Chimpanzee, Orangutan, and Tamarin tabs of the TabbedPage, each with a monkey picture and its taxonomy, on iOS and Android, in the light theme on the left and the dark theme on the right](images/tabbedpagedemo.png)

## What's in the sample

- **Monkey tabs**: `TabbedPageDemoPage` sets its `ItemsSource` to three monkeys, and its `ItemTemplate` creates a `ContentPage` for each one, with the monkey's name as the tab title.
- **Monkey details**: Each page shows the monkey's picture and its taxonomy. The Subfamily and Tribe rows are hidden for monkeys that don't have them, with `NonNullToBooleanConverter`.
- **C# version**: `TabbedPageDemoPageCS` builds the same page in C#.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `TabbedPageDemo.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build TabbedPageDemo/TabbedPageDemo.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control and the navigation chrome, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The monkey pictures are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Monkeys` with their license file, so the sample works offline.

## Learn more

- [Tabbed Page](https://learn.microsoft.com/dotnet/maui/user-interface/pages/tabbedpage)
