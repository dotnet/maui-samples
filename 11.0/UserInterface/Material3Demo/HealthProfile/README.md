---
name: .NET MAUI - Material3
description: This sample demonstrates how Material 3 controls render in a .NET MAUI app with light and dark themes.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-material3
---

# Material3

.NET Multi-platform App UI (.NET MAUI) apps can enable Material 3 styling on Android by setting the `UseMaterial3` build property to `true` in the project file. This sample is a health profile app that enables Material 3 and shows how common controls render in light and dark themes.

![The Profile page of the Material3 sample on Android, in the light theme on the left and the dark theme on the right](images/healthprofile.png)

## What's in the sample

The app is a `TabbedPage` with two tabs:

- **Dashboard**: A health summary for today, with `ProgressBar` controls for steps taken and a health score.
- **Profile**: A health profile form that shows how common controls render with Material 3, including `SearchBar`, `Entry`, `Editor`, `DatePicker`, `Picker`, `Slider`, `ProgressBar`, `RadioButton`, `CheckBox`, `Switch`, `Button`, and `ImageButton`.
- **Material 3 handler customization**: The **Allergies** editor capitalizes text as you type. `Platforms/Android/MaterialEditorSetup.cs` sets `EditorHandler2.PlatformViewFactory` to create `UppercaseMaterialEditText`, a subclass of the public `MauiMaterialEditText`, for the `AllergiesEditor` control only, with the same Material 3 setup as the default platform view. Every other `Editor` keeps the default platform view.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and an Android emulator or device.
1. Open `HealthProfile.slnx` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build HealthProfile/HealthProfile.csproj -t:Run -f net11.0-android
   ```

## Notes

- The project targets Android only (`net11.0-android`), because Material 3 styling with `UseMaterial3` applies to Android.

## Learn more

- [.NET MAUI Material 3](https://learn.microsoft.com/dotnet/maui/user-interface/material-design)
- [Customize .NET MAUI controls with handlers](https://learn.microsoft.com/dotnet/maui/user-interface/handlers/customize)
- [Material Design 3 Components](https://m3.material.io/components)
- [Google Material Android API Reference (com.google.android.material)](https://developer.android.com/reference/com/google/android/material/classes)
