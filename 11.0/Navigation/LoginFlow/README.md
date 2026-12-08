---
name: .NET MAUI - LoginNavigation
description: "How to manipulate the navigation stack in order to only display the main page of the application once the user's logged in"
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-loginflow
---

# LoginNavigation

This .NET Multi-platform App UI (.NET MAUI) sample shows how to manipulate the navigation stack of a `NavigationPage` so that the app displays its main page only once the user has successfully logged in. After you log in or sign up, you can't navigate back to the login pages.

![The login, sign up, and signed-in main pages on iOS and Android, in the light theme on the left and the dark theme on the right](images/loginflow.png)

## What's in the sample

- **Login page**: `LoginPage` shows the demo credentials. **Login** checks them, calls `InsertPageBefore` to put `MainPage` before the login page, and then calls `PopAsync`.
- **Sign-up page**: **Sign Up** on the login page calls `PushAsync` to open `SignUpPage`, which accepts any username and password, as long as the email address contains `@`. It inserts `MainPage` at the root of the stack, and then calls `PopToRootAsync`.
- **Main page**: `MainPage` replaces the login page on the navigation stack, so there's no back button. **Logout** calls `InsertPageBefore` to put the login page back, and then calls `PopAsync`.
- **XAML and C# pages**: `LoginPageCS`, `SignUpPageCS`, and `MainPageCS` build the same pages in C#, to show both approaches to creating a login flow.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `LoginNavigation.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build LoginNavigation/LoginNavigation.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation code it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, including the `NavigationPage` bar, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into. `App.xaml` adds a few sample-specific styles, such as the error message. The C# pages use the same styles through `AppResources` and `DemoChrome.cs`.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [Manipulate the navigation stack](https://learn.microsoft.com/dotnet/maui/user-interface/pages/navigationpage#manipulate-the-navigation-stack)
