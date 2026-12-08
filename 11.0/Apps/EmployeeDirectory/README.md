---
name: .NET MAUI - Employee Directory
description: A comprehensive employee directory application demonstrating .NET MAUI capabilities with dual UI implementations (C# and XAML), platform-specific services, and data management.
page_type: sample
languages:
- csharp
products:
- dotnet-maui
urlFragment: employee-directory
---

# Employee Directory (.NET MAUI)

This employee directory app is a contact management system built with .NET Multi-platform App UI (.NET MAUI). It implements the same UI twice, in C# and in XAML, and shows the MVVM pattern, platform-specific services, data binding, navigation between pages, and data persistence with the file system.

![The Employee Directory favorites list on Android, grouped by last name](Screenshots/employee-directory.png)

## What's in the sample

- **Employee list**: `EmployeeListXaml` and `EmployeeListView` show your favorite employees in a grouped `CollectionView`, inside a `NavigationPage`.
- **Employee details**: `EmployeeXaml` and `EmployeeView` show an employee's details, with a `Switch` that marks the employee as a favorite.
- **Search**: `SearchListXaml` and `SearchListView` filter the directory as you type in an `Entry`.
- **Login**: `LoginXaml` and `LoginView` provide a simple sign-in page. The C# UI shows `LoginView` as a modal page when `LoginViewModel.ShouldShowLogin` returns `true`.
- **Platform integration**: `IPhoneFeatureService` defines call, email, browse, tweet, and map actions, and `AndroidPhoneFeatureService` and `iOSPhoneFeatureService` implement them.
- **Data management**: `MemoryDirectoryService.FromCsv` loads the employees from `Resources/Raw/XamarinDirectory.csv`, and `XmlFavoritesRepository` saves your favorites.

## Switch between the C# and XAML UI

To switch between the C# and XAML UI implementations, change the `uiImplementation` field in `App.xaml.cs`. The default is the XAML UI.

```csharp
// For C# UI
private static UIImplementation uiImplementation = UIImplementation.CSharp;

// For XAML UI
private static UIImplementation uiImplementation = UIImplementation.Xaml;
```

## Architecture

The app follows a clean architecture pattern. The `EmployeeDirectory.Core` project holds the shared code, and the `EmployeeDirectory` app project holds the views and the platform code:

- **ViewModels**: Business logic and data binding.
- **Views**: The C# UI in `Views/CSharp` and the XAML UI in `Views/Xaml`.
- **Services**: Data access and platform-specific functionality.
- **Data**: Models and data management.
- **Utilities**: Helper classes and extensions.

## Platform-specific features

The platform-specific services in `Platforms/Android` and `Platforms/iOS` provide:

- **Phone calls**: Direct dialing.
- **Email**: Launch the email client with the recipient filled in.
- **Web browsing**: Open URLs in the default browser.
- **Social media**: Open Twitter for the employee's handle.
- **Maps**: Open addresses in a maps app.

## Data management

Employee data is loaded from a CSV file and cached for performance. The app supports:

- CSV parsing and data loading with `CsvReader`.
- In-memory caching in `MemoryDirectoryService`.
- Search and filtering.
- Favorites persistence in `XamarinFavorites.json` in the app data folder. Despite its name, `XmlFavoritesRepository` serializes the favorites as JSON.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `EmployeeDirectory.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build EmployeeDirectory/EmployeeDirectory.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Learn more

- [CollectionView](https://learn.microsoft.com/dotnet/maui/user-interface/controls/collectionview/)
- [NavigationPage](https://learn.microsoft.com/dotnet/maui/user-interface/pages/navigationpage)
- [Invoke platform code](https://learn.microsoft.com/dotnet/maui/platform-integration/invoke-platform-code)
