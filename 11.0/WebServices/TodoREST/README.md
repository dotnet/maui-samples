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

This .NET Multi-platform App UI (.NET MAUI) sample is a Todo list application where the data is stored and accessed from a REST-based web service, with `HttpClient` and `System.Text.Json`. The web service code is in the TodoAPI project.

![The todo list and item editor on iOS, and the list on Android, in the light theme on the left and the dark theme on the right](images/todorest.png)

## What's in the sample

- **Todo list**: `TodoListPage` shows the list of tasks.
- **Todo item**: `TodoItemPage` adds, edits, and deletes a task, and sets its status to done.
- **REST client**: `RestService` calls the web service with `HttpClient` (`GetAsync`, `PostAsync`, `PutAsync`, and `DeleteAsync`) and serializes the tasks with `JsonSerializer`. `Constants.cs` holds the web service address.
- **Web service**: The TodoAPI project is an ASP.NET Core web API. Its `TodoItemsController` stores the tasks in an in-memory collection.

The [TodoSQLite](../../Data/TodoSQLite) sample is the same app, with a local SQLite database as its data layer.

## Run the web service

Start the TodoAPI project before you run the app, for example with `dotnet run --launch-profile https` in the `TodoAPI` folder. If you haven't used HTTPS with ASP.NET Core on your machine before, trust the development certificate first with `dotnet dev-certs https --trust`. The web service listens on `https://localhost:5001`, which is the address in `Constants.cs`. The Android emulator reaches your machine at `10.0.2.2` instead of `localhost`, and the app uses that address on Android.

If the app can't reach the web service, the list stays empty and explains that the service might not be running.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Start the web service, as described in [Run the web service](#run-the-web-service).
1. Open `TodoREST.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build TodoREST/TodoREST.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes.
- The app uses the [Young Serif](https://fonts.google.com/specimen/Young+Serif) and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License), and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The empty list illustration is a 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Emoji` with its license file.

## Learn more

- [Consume a REST-based web service](https://learn.microsoft.com/dotnet/maui/data-cloud/rest)
- [Connect to local web services from iOS simulators and Android emulators](https://learn.microsoft.com/dotnet/maui/data-cloud/local-web-services)
