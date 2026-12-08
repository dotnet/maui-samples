---
name: .NET MAUI - A simple note taking app
description: This sample demonstrates using local storage to create notes. It's used by the Create a .NET MAUI app tutorial.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: tutorial-notes
---

# Use local storage to save and load notes

This sample demonstrates how to use local storage to save and load notes to and from the user's device. This code was created from following the [Create a .NET MAUI app](https://learn.microsoft.com/dotnet/maui/tutorials/notes-app/) tutorial. It's a .NET Multi-platform App UI (.NET MAUI) app that stores each note as a text file in `FileSystem.AppDataDirectory`.

## What's in the sample

- **Notes**: `AllNotesPage` lists the saved notes in a `CollectionView`, loaded from the `*.notes.txt` files in `FileSystem.AppDataDirectory`.
- **Note**: `NotePage` edits a note in an `Editor`, and saves or deletes its file. It receives the note to load with `QueryProperty` and Shell navigation.
- **About**: `AboutPage` shows the app name and version from `AppInfo`, and opens the .NET MAUI website with `Launcher`.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `Notes.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build Notes.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Learn more

- [Create a .NET MAUI app](https://learn.microsoft.com/dotnet/maui/tutorials/notes-app/)
- [Shell navigation](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/navigation)
