---
name: .NET MAUI - Modal Pages
description: "This sample demonstrates how to navigate to modal pages (navigation)"
page_type: sample
languages:
- csharp
products:
- dotnet-maui
urlFragment: navigation-modal
---

# Modal Pages

This .NET Multi-platform App UI (.NET MAUI) sample shows how to navigate to modal pages with `PushModalAsync` and `PopModalAsync`.

![The contacts list and the modal contact details page on iOS and Android, in the light theme on the left and the dark theme on the right](images/modalnavigation.png)

## What's in the sample

- **Contacts**: `MainPage` lists contacts in a `CollectionView`. Tap a contact to set it as the `BindingContext` of a new `DetailPage`, and push that page onto the modal stack with `PushModalAsync`.
- **Contact details**: `DetailPage` shows the contact. Its **Dismiss** button calls `PopModalAsync`.
- **No NavigationPage**: The app doesn't use a `NavigationPage`, because modal navigation doesn't need one.
- **XAML and C# pages**: `MainPageCS` and `DetailPageCS` build the same pages in C#.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `ModalNavigation.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build ModalNavigation/ModalNavigation.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Notes

- On Android, the system Back button or gesture also closes the modal page.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation code it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into. `App.xaml` adds a few sample-specific styles, such as the contact avatar. The C# pages use the same styles through `AppResources` and `DemoChrome.cs`.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [Perform modal navigation](https://learn.microsoft.com/dotnet/maui/user-interface/pages/navigationpage#perform-modal-navigation)
