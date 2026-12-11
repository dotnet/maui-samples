---
name: .NET MAUI - Shell route templates
description: Demonstrates absolute Shell navigation with required, optional, defaulted, constrained, catch-all, and mixed route-template parameters.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: navigation-shell-route-templates
---

# Shell route templates

This .NET Multi-platform App UI (.NET MAUI) 11 sample is a small trip-planning route lab for Shell route templates. Its route matrix runs every route-template form introduced by [dotnet/maui#35110](https://github.com/dotnet/maui/pull/35110), navigates to a result page, and compares the delivered parameter with the expected value.

![The route matrix and a route result page with a PASS badge on iOS and Android, in the light theme on the left and the dark theme on the right](images/shellroutetemplates.png)

> [!IMPORTANT]
> Route templates support **absolute navigation only** in this release. Every example uses a URI beginning with `//routes`. Do not use these templates with relative navigation.

## What's in the sample

- **Route matrix**: `MainPage` lists one card per route-template form, with its registered template and the absolute URI that **Run** navigates to with `Shell.Current.GoToAsync`.
- **Route templates**: `AppShell.xaml.cs` registers required, optional, defaulted, constrained, catch-all, and mixed route templates with `Routing.RegisterRoute`. The constraints are the ones that the shipping parser implements: `int`, `long`, `double`, `bool`, `guid`, and `alpha`.
- **Path parameters**: Path parameters flow through both `[QueryProperty]` and `IQueryAttributable`. The required and mixed-segment result pages use `[QueryProperty]`, and the other result pages use `IQueryAttributable`.
- **Result pages**: Each result page verifies the resolved value. It shows the value that the destination page received, the expected value, and a **PASS** or **FAIL** badge.

## Requirements

- .NET SDK `11.0.100`
- .NET MAUI workload
- .NET MAUI `11.0.20`, supplied by `11.0/Directory.Build.props`
- Android, iOS, or Mac Catalyst tooling for the target you run

## Route matrix

Optional and default parameters must be the final segment. Catch-all parameters must also be last. The shipping implementation supports one parameter per mixed segment and one constraint per parameter.

| Form | Registered template | Absolute URI used by the sample | Delivered value |
|---|---|---|---|
| Required | `trip/{tripId}` | `//routes/trip/SEA-204` | `tripId = SEA-204` |
| Optional, present | `traveler/{name?}` | `//routes/traveler/Ada` | `name = Ada` |
| Optional, absent | `traveler/{name?}` | `//routes/traveler` | `name` is not supplied |
| Default | `rating/{stars=5}` | `//routes/rating` | `stars = 5` |
| `int` constraint | `reservation/{reservationId:int}` | `//routes/reservation/42` | `reservationId = 42` |
| `long` constraint | `loyalty/{points:long}` | `//routes/loyalty/9000000000` | `points = 9000000000` |
| `double` constraint | `budget/{amount:double}` | `//routes/budget/1299.50` | `amount = 1299.50` |
| `bool` constraint | `toggle/{enabled:bool}` | `//routes/toggle/true` | `enabled = true` |
| `guid` constraint | `booking/{reference:guid}` | `//routes/booking/550e8400-e29b-41d4-a716-446655440000` | `reference` is the GUID |
| `alpha` constraint | `region/{name:alpha}` | `//routes/region/Pacific` | `name = Pacific` |
| Catch-all | `files/{*path}` | `//routes/files/trips/SEA-204/receipt.pdf` | `path = trips/SEA-204/receipt.pdf` |
| Mixed segment | `trip-{tripId}-summary` | `//routes/trip-SEA-204-summary` | `tripId = SEA-204` |

The app appends a `caseId` query string solely to select the expected matrix row. The values shown above come from the path template.

## Key files

| File | Purpose |
|---|---|
| `src/AppShell.xaml.cs` | Registers each route template. |
| `src/Models/RouteCatalog.cs` | Defines the testable route matrix and expected values. |
| `src/ViewModels/MainPageViewModel.cs` | Executes each absolute navigation URI. |
| `src/QueryPropertyResultPage.xaml.cs` | Receives required and mixed parameters through `[QueryProperty]`. |
| `src/AttributableResultPage.xaml.cs` | Receives the other parameters through `IQueryAttributable`. |

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `src/ShellRouteTemplates.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build src/ShellRouteTemplates.csproj -t:Run -f net11.0-maccatalyst
   ```

   For other platforms, use `net11.0-android`, `net11.0-ios`, or `net11.0-windows10.0.19041.0`. In Visual Studio Code or Visual Studio, you can also select the `net11.0-ios` target and an iOS simulator.
1. On the route matrix, choose **Run** for each row. The destination page displays `PASS` when the actual path parameter matches the expected value.

## Styling and assets

All styling lives in resource dictionaries, so the pages contain little more than the route data they display:

- `src/Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `src/Resources/Styles/Styles.xaml` defines implicit styles that theme every control, including the Shell navigation bar, and explicit styles such as `Title1`, `Card`, `Hint`, and `StatusPill` that pages opt into. `RouteResultView` colors the PASS and FAIL badge with the `DeepGreen` and `DeepRose` tokens.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `src/Resources/Fonts`.

## Learn more

- [Shell navigation](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/navigation)
- [.NET MAUI for .NET 11 release notes](https://learn.microsoft.com/dotnet/maui/whats-new/dotnet-11?view=net-maui-11.0)
- [Feature PR: Shell route templates with path parameters](https://github.com/dotnet/maui/pull/35110)
- [Shipping route-template parser](https://github.com/dotnet/maui/blob/e45600b065c6636c73fefdc8406bf8881f65e9d4/src/Controls/src/Core/Shell/RouteTemplate.cs)
- [Shipping route-template tests](https://github.com/dotnet/maui/blob/e45600b065c6636c73fefdc8406bf8881f65e9d4/src/Controls/tests/Core.UnitTests/ShellRouteTemplatesTests.cs)
