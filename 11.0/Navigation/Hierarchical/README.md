---
name: .NET MAUI - WorkingWithNavigation
description: "How to perform hierarchical navigation through a stack of pages in .NET MAUI"
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-hierarchical
---

# WorkingWithNavigation

This .NET Multi-platform App UI (.NET MAUI) sample shows how to perform hierarchical navigation through a stack of pages in a `NavigationPage`. You push pages onto the navigation stack, pop them, return to the root page, insert pages before other pages, and remove pages from the stack.

![Pages 1, 2, and 3 of the hierarchical navigation sample on iOS and Android, each with its navigation buttons and the current navigation stack, in the light theme on the left and the dark theme on the right](images/hierarchical.png)

## What's in the sample

Each page names the navigation API it demonstrates and shows its buttons in a card. Below the buttons, a *Navigation stack* card lists the pages on the stack, top page first, so you can watch `PushAsync`, `PopAsync`, `PopToRootAsync`, `InsertPageBefore`, and `RemovePage` change it.

- **Page 1**: The root page, which `App` wraps in a `NavigationPage`. **Next Page** calls `PushAsync` to open Page 2.
- **Page 2**: **Next Page** pushes Page 3, and **Previous Page** calls `PopAsync`.
- **Page 3**: **Previous Page** calls `PopAsync`, **Return to Root Page** calls `PopToRootAsync`, **Insert Page 2a Before Page 3** calls `InsertPageBefore`, and **Remove Page 2** calls `RemovePage`.
- **Page 2a**: The page that `InsertPageBefore` adds. Its **Next Page** and **Previous Page** buttons work like the ones on Page 2.
- **Back button accessibility**: Page 2 sets `NavigationPage.BackButtonAccessibilityLabel` in XAML, so TalkBack on Android announces its back button as "Back to Page 1" instead of the platform default. Page 2a sets the label in code from the page before it on the navigation stack.
- **XAML and C# pages**: The app uses the XAML pages in the `Xaml` folder. The `CSharp` folder builds the same pages in C#, to show both approaches to creating the user interface.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `WorkingWithNavigation.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build WorkingWithNavigation/WorkingWithNavigation.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Notes

- On iOS, VoiceOver currently announces the previous page's title for the back button, not the `NavigationPage.BackButtonAccessibilityLabel` value.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation code it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, including the `NavigationPage` bar, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into. The C# pages use the same styles through `AppResources` and `CSharp/DemoChrome.cs`.
- `Controls/NavigationStackView` displays `Navigation.NavigationStack`. It isn't needed for navigation; it only makes the stack visible.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [NavigationPage](https://learn.microsoft.com/dotnet/maui/user-interface/pages/navigationpage)
