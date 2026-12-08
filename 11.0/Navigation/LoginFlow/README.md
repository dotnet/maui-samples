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

This sample demonstrates how to manipulate the navigation stack in order to only display the main page of the application once the user has successfully logged in. The app shows login and sign-up functionality with proper navigation stack management to prevent users from navigating back to login screens after authentication.

The sample includes both XAML and programmatic C# implementations of the user interface to demonstrate different approaches to creating login flows in .NET MAUI.

The login page shows the demo credentials, and the sign-up page accepts any details with a valid email address. After you log in or sign up, the main page replaces the login page on the navigation stack, so there's no back button; **Logout** puts the login page back. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/loginflow-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/loginflow-light.png">
  <img alt="The login, sign up, and signed-in main pages on iOS and Android" src="images/loginflow-light.png">
</picture>

For more information about this sample, see [Manipulate the navigation stack](https://learn.microsoft.com/dotnet/maui/user-interface/pages/navigationpage#manipulate-the-navigation-stack).

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the navigation code it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, including the `NavigationPage` bar, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into. `App.xaml` adds a few sample-specific styles, such as the error message. The C# pages use the same styles through `AppResources` and `DemoChrome.cs`.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
