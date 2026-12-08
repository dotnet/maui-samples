---
name: .NET MAUI - PassingData
description: "This sample demonstrates how to pass data between pages when navigating"
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-passingdata
---

# PassingData

This .NET Multi-platform App UI (.NET MAUI) sample shows how to pass data between pages when you navigate with a `NavigationPage`: through a page constructor, and through the `BindingContext` of the next page.

![The main page showing the date passed to its constructor, and the second page showing a contact passed as its BindingContext, on iOS and Android, in the light theme on the left and the dark theme on the right](images/passingdata.png)

## What's in the sample

Each page says how its data arrived.

- **Main page**: `App` passes the current date and time to the `MainPage` constructor, and the page displays it.
- **Second page**: **Next Page** sets the `BindingContext` of a new `SecondPage` to a `Contact`, and pushes the page with `PushAsync`. Its labels display the contact through data bindings, and **Previous Page** calls `PopAsync`.
- **XAML and C# pages**: `MainPageCS` and `SecondPageCS` build the same pages in C#, to show both approaches to passing data and creating pages.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `PassingData.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build PassingData/PassingData.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation code it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, including the `NavigationPage` bar, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into. `App.xaml` adds a few sample-specific styles, such as the contact avatar and the code snippets. The C# pages use the same styles through `AppResources` and `DemoChrome.cs`.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [Pass data during navigation](https://learn.microsoft.com/dotnet/maui/user-interface/pages/navigationpage#pass-data-during-navigation)
- [Data binding](https://learn.microsoft.com/dotnet/maui/fundamentals/data-binding/)
