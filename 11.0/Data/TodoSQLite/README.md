---
name: .NET MAUI - Local Database with SQLite
description: This sample demonstrates how to store data in a local database using SQLite.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: database-sqlite
---

# Local Database with SQLite

This sample demonstrates how to store data in a local database using SQLite in .NET Multi-platform App UI (.NET MAUI) applications. It uses [sqlite-net](https://github.com/praeclarum/sqlite-net) to save a todo list in a database file on the device, so the tasks are still there after you restart the app.

![The todo list and item editor on iOS, and the list on Android, in the light theme on the left and the dark theme on the right](images/todosqlite.png)

## What's in the sample

The app is a small todo list. You can add tasks, edit their names and notes, mark them as done, and delete them.

- **Todo list**: `Views/TodoListPage.xaml` lists the saved tasks in a `CollectionView`. Tap a task, or **Add New Item**, to open the editor with Shell navigation.
- **Todo item**: `Views/TodoItemPage.xaml` edits a task's name and notes, marks it as done with a `Switch`, and saves or deletes it. `AppShell.xaml.cs` registers its route.
- **Database**: The `TodoItemDatabase` class in `Data/TodoItemDatabase.cs` creates the table and gets, saves, and deletes `TodoItem` objects with sqlite-net. `Constants.cs` defines the database file name, the open flags, and the path in `FileSystem.AppDataDirectory`.

The [TodoREST](../../WebServices/TodoREST) sample is the same app, with a REST web service as its data layer.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `TodoSQLite.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build TodoSQLite/TodoSQLite.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes.
- The app uses the [Young Serif](https://fonts.google.com/specimen/Young+Serif) and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License), and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The empty list illustration is a 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Emoji` with its license file.

## Learn more

- [Local databases with SQLite](https://learn.microsoft.com/dotnet/maui/data-cloud/database-sqlite)
