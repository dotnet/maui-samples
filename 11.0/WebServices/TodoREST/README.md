---
name: .NET MAUI - Consume a REST-based web service
description: This sample demonstrates a Todo list application where the data is stored and accessed from a REST-based web service.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: webservices-rest
---

# Consume a REST-based web service

This sample demonstrates a Todo list application where the data is stored and accessed from a REST-based web service. The web service code is in the TodoAPI project.

The app functionality is:

- View a list of tasks.
- Add, edit, and delete tasks.
- Set a task's status to 'done'.

In all cases the tasks are stored in an in-memory collection that's accessed through a REST-based web service. The [TodoSQLite](../../Data/TodoSQLite) sample is the same app, with a local SQLite database as its data layer. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/todorest-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/todorest-light.png">
  <img alt="The todo list and item editor on iOS, and the list on Android" src="images/todorest-light.png">
</picture>

## Run the web service

Start the TodoAPI project before you run the app, for example with `dotnet run --launch-profile https` in the `TodoAPI` folder. If you haven't used HTTPS with ASP.NET Core on your machine before, trust the development certificate first with `dotnet dev-certs https --trust`. The web service listens on `https://localhost:5001`, which is the address in `Constants.cs`. The Android emulator reaches your machine at `10.0.2.2` instead of `localhost`, and the app uses that address on Android.

If the app can't reach the web service, the list stays empty and explains that the service might not be running.

For more information about the sample see:

- [Consume a REST-based web service](https://learn.microsoft.com/dotnet/maui/data-cloud/rest)
- [Connect to local web services from iOS simulators and Android emulators](https://learn.microsoft.com/dotnet/maui/data-cloud/local-web-services)

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes.
- The app uses the [Young Serif](https://fonts.google.com/specimen/Young+Serif) and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License), and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The empty list illustration is a 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Emoji` with its license file.
