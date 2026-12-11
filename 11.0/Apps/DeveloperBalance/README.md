---
name: .NET MAUI - Developer Balance
description: Bringing balance to the .NET developer's life one "to do" at a time.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: developer-balance
---

# Developer Balance

*Developer Balance* is a "to do" app, built with .NET Multi-platform App UI (.NET MAUI), that demonstrates the fundamental community libraries and development patterns we recommend, such as MVVM with CommunityToolkit.Mvvm, Shell navigation, and SQLite storage. It's the inspiration for a new optional project template in .NET 9, and first appeared at [.NET Conf 2024](https://youtu.be/ikSNL-lxolc?si=6STz-dR9WFMvCigu&t=2089).

![Developer Balance pages on Android, iOS, and Mac Catalyst, in the light and dark themes, around the text dotnet new maui](Screenshots/dotnetnewmaui.png "Developer Balance app screenshot")

## What's in the sample

- **Dashboard**: `MainPage` shows a doughnut chart of task categories (`SfCircularChart` with `DoughnutSeries`), project cards in a horizontal `CollectionView`, and tasks in a `BindableLayout`, inside an `SfPullToRefresh`.
- **Projects**: `ProjectListPage` lists the projects, and `ProjectDetailPage` edits a project's name, description, category, icon, tags, and tasks.
- **Tasks**: `TaskDetailPage` edits a task's title, completion, and project.
- **Manage Meta**: `ManageMetaPage` edits categories and tags, and its **Reset App** toolbar item resets the app's data.
- **Navigation**: `AppShell` is a flyout with the Dashboard, Projects, and Manage Meta pages. `MauiProgram.cs` registers the detail pages as the `project` and `task` routes with `AddTransientWithShellRoute`. The flyout footer has an `SfSegmentedControl` that switches between the light and dark themes with `UserAppTheme`.
- **Data**: The repositories in the `Data` folder store projects, tasks, categories, and tags in a SQLite database with `Microsoft.Data.Sqlite`. `SeedDataService` seeds it from `Resources/Raw/SeedData.json`.
- **MVVM**: The page models in the `PageModels` folder use `[ObservableProperty]` and `[RelayCommand]` from CommunityToolkit.Mvvm.
- **Accessibility**: The pages set `SemanticProperties`, and on Windows, handler mappings in `MauiProgram.cs` make the `CollectionView` and the category chart keyboard accessible.

![Developer Balance Windows app screenshot](Screenshots/DeveloperBalance.png "Developer Balance Windows app screenshot")

## Libraries

- [CommunityToolkit.Mvvm](https://learn.microsoft.com/windows/communitytoolkit/mvvm/introduction)
- [CommunityToolkit.Maui](https://github.com/CommunityToolkit/Maui)
- [Microsoft.Data.Sqlite](https://learn.microsoft.com/dotnet/standard/data/sqlite)
- [Syncfusion Toolkit for .NET MAUI](https://help.syncfusion.com/maui-toolkit)

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `DeveloperBalance.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build DeveloperBalance.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Learn more

- [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui)
- [.NET MAUI Shell flyout](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/flyout)
- [CollectionView](https://learn.microsoft.com/dotnet/maui/user-interface/controls/collectionview/)
