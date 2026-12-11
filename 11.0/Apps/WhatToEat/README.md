---
name: .NET MAUI - WhatToEat
description: WhatToEat application that demonstrates how to effectively use Shell for intuitive navigation and seamless app structuring.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: apps-whattoeat
---

# WhatToEat

WhatToEat is a .NET Multi-platform App UI (.NET MAUI) recipe app that shows how to use Shell for intuitive navigation and app structure. It covers navigation patterns and route management, such as `Routing.RegisterRoute`, `GoToAsync`, and query parameters, to help you build robust and user-friendly apps.

![The WhatToEat search results page on Android](images/screen_search_recipes.png)

## What's in the sample

- **Recipe Search**: `StartingPage` has a `SearchBar`, and buttons that search by meal type and by diet.
- **Search results**: `SearchResultsPage` shows the matching recipes in a `CollectionView`. `MockRestService` returns built-in sample recipes after a simulated network delay.
- **Search result details**: `SearchResultDetailPage` lists a recipe's ingredients, opens the full recipe with `Launcher.OpenAsync`, and has an **Add to My Recipes** button.
- **My Recipes**: `MyRecipesPage` shows your saved recipes in a `CarouselView`, with a **New** toolbar item.
- **Recipe details, new recipe, and edit recipe**: `RecipeDetailPage`, `NewRecipePage`, and `EditRecipePage` view, create, update, and delete your recipes. `MockDataStore` keeps them in memory.
- **Shell navigation**: `AppShell.xaml` defines a `TabBar` with **Recipe Search** and **My Recipes** tabs, and `AppShell.xaml.cs` registers the detail pages with `Routing.RegisterRoute`. The view models navigate with `Shell.Current.GoToAsync`, pass search terms and recipe IDs as query parameters that the target view models receive through `[QueryProperty]`, and go back with `..` and `../..`.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `src/WhatToEat.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build src/WhatToEat/WhatToEat.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Learn more

- [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/)
- [.NET MAUI on GitHub](https://github.com/dotnet/maui)
- [.NET MAUI Shell navigation](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/navigation)
- [.NET MAUI Shell tabs](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/tabs)
