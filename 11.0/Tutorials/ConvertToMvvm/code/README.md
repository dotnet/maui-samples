---
name: .NET MAUI - Upgrade note taking app with MVVM
description: This sample demonstrates upgrading the note taking app, created by a tutorial, with MVVM concepts. This code is produced by following the 'Upgrade your app with MVVM concepts' tutorial.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: tutorial-mvvm
---

# Upgrade your app with MVVM concepts

This sample demonstrates using the code from the first tutorial, [Create a .NET MAUI app](https://learn.microsoft.com/dotnet/maui/tutorials/notes-app/), and then upgrading the code to use MVVM concepts and patterns. This code is created by following the [Upgrade your app with MVVM concepts](https://learn.microsoft.com/dotnet/maui/tutorials/notes-mvvm/) tutorial. The .NET Multi-platform App UI (.NET MAUI) app's logic moves from the pages' code-behind into view models that use the MVVM Toolkit (`CommunityToolkit.Mvvm`).

## What's in the sample

- **Notes**: `AllNotesPage` binds to `NotesViewModel`, which loads the notes and handles the add and select commands with `AsyncRelayCommand`. It implements `IQueryAttributable` to update the list when a note is saved or deleted.
- **Note**: `NotePage` binds to `NoteViewModel`, an `ObservableObject` that wraps the `Note` model and exposes save and delete commands.
- **About**: `AboutPage` binds to `AboutViewModel`, which reads `AppInfo` and opens the .NET MAUI website with `Launcher`.
- **Model**: `Models/Note.cs` saves, loads, and deletes the note files in `FileSystem.AppDataDirectory`.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `Notes.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build Notes.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Learn more

- [Upgrade your app with MVVM concepts](https://learn.microsoft.com/dotnet/maui/tutorials/notes-mvvm/)
- [Data binding and MVVM](https://learn.microsoft.com/dotnet/maui/xaml/fundamentals/mvvm)
- [MVVM Toolkit](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/)
