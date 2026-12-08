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

This sample demonstrates how to store data in a local database using SQLite in .NET MAUI applications.

The app is a small todo list. You can add tasks, edit their names and notes, mark them as done, and delete them. The `TodoItemDatabase` class saves the tasks with [sqlite-net](https://github.com/praeclarum/sqlite-net) in a database file on the device, so they're still there after you restart the app. The [TodoREST](../../WebServices/TodoREST) sample is the same app, with a REST web service as its data layer. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/todosqlite-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/todosqlite-light.png">
  <img alt="The todo list and item editor on iOS, and the list on Android" src="images/todosqlite-light.png">
</picture>

For more information about the sample see [Local databases with SQLite](https://learn.microsoft.com/dotnet/maui/data-cloud/database-sqlite).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes.
- The app uses the [Young Serif](https://fonts.google.com/specimen/Young+Serif) and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License), and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The empty list illustration is a 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Emoji` with its license file.
