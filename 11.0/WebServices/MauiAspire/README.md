---
name: .NET MAUI - Aspire Integration
description: "This sample demonstrates how to integrate .NET MAUI applications with Aspire for simplified service orchestration, discovery, and development. It showcases connecting a MAUI app to a web API using Aspire's App Host and service defaults."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
- dotnet-aspire
urlFragment: maui-aspire-integration
---

# .NET MAUI with Aspire

This sample shows how [Aspire](https://learn.microsoft.com/dotnet/aspire/get-started/aspire-overview) connects .NET Multi-platform App UI (.NET MAUI) apps to a local web API during development. The Aspire AppHost starts `SampleWebApi`, and three .NET MAUI clients find it through service discovery, with `AddServiceDefaults` and a typed `HttpClient`.

![The weather dashboard in SampleMauiApp, SampleBlazorHybridApp and SampleHybridWebViewApp on iOS, in the light theme on the left and the dark theme on the right](images/mauiaspire.png)

## What's in the sample

With service discovery there are no hardcoded URLs, no `10.0.2.2` for Android, and no certificate workarounds. On iOS and Android the AppHost sets up Dev Tunnels so emulators and simulators can reach the API, and every app sends telemetry to the Aspire dashboard. Each client shows a five-day forecast from the same API, built with a different UI technology:

- **SampleMauiApp**: A XAML page that calls the API through a typed `HttpClient` (`WeatherService`).
- **SampleBlazorHybridApp**: A Blazor component in a `BlazorWebView` that injects the same kind of typed client.
- **SampleHybridWebViewApp**: An HTML page in a `HybridWebView` that asks C# for the data with `SendRawMessage`. C# calls the API through `WeatherProxy` and returns the result with `InvokeJavaScriptAsync`.
- **SampleWebApi**: An ASP.NET Core API with a `/WeatherForecast` endpoint.
- **MauiAspire.AppHost**: The Aspire AppHost that orchestrates the API, the apps, and the Dev Tunnels.
- **MauiApp.ServiceDefaults**: Service discovery, resilience, and OpenTelemetry for the .NET MAUI apps.
- **MauiAspire.ServiceDefaults**: The same defaults for the web API.

> [!IMPORTANT]
> The .NET MAUI integration with Aspire is in preview. Some features are still being implemented, and integration with Visual Studio 2026 is not complete yet.

## How it works

`AppHost.cs` registers the API as `webapi` and passes a reference to it to each app and device:

```csharp
var webapi = builder.AddProject<Projects.SampleWebApi>("webapi");

var mauiapp = builder.AddMauiProject("mauiapp", "../SampleMauiApp/SampleMauiApp.csproj");

mauiapp.AddMacCatalystDevice()
    .WithReference(webapi);

mauiapp.AddAndroidEmulator()
    .WithOtlpDevTunnel()
    .WithReference(webapi, publicDevTunnel);
```

Each app's `MauiProgram.cs` adds the service defaults and an `HttpClient` whose base address uses that name. The `https+http://` scheme prefers HTTPS and falls back to HTTP. In `SampleMauiApp`:

```csharp
// Add service defaults & Aspire components.
builder.AddServiceDefaults();

builder.Services.AddHttpClient<IWeatherService, WeatherService>(client =>
{
    client.BaseAddress = new("https+http://webapi");
});
```

## Add Aspire to your own .NET MAUI app

1. Create a .NET MAUI service defaults project, and reference it from your app:

   ```bash
   dotnet new maui-aspire-servicedefaults -n YourApp.MauiServiceDefaults
   dotnet add YourMauiApp.csproj reference YourApp.MauiServiceDefaults/YourApp.MauiServiceDefaults.csproj
   ```

1. Create an AppHost, and reference your web service from it:

   ```bash
   dotnet new aspire-apphost -n YourApp.AppHost
   dotnet add YourApp.AppHost.csproj reference YourWebService/YourWebService.csproj
   ```

   .NET MAUI projects aren't project references of the AppHost. Register them in code with `AddMauiProject`, as shown above.

1. In `MauiProgram.cs`, call `builder.AddServiceDefaults()` and give your `HttpClient` a base address with the service name from the AppHost, such as `https+http://webapi`.

> [!TIP]
> To send metrics and traces from the .NET MAUI SDK itself, uncomment the `Microsoft.Maui` meter and tracing source in the service defaults project's `Extensions.cs`. This can produce a lot of telemetry.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst. Also install [Aspire 13](https://learn.microsoft.com/dotnet/aspire/fundamentals/setup-tooling) or later.
1. The apps get their data from the AppHost, so start it first. The solution is `MauiAspire.sln`.

   - **Command line**: from the `MauiAspire.AppHost` folder, run `aspire run` or `dotnet run`.
   - **Visual Studio**: set `MauiAspire.AppHost` as the startup project and press F5.
   - **Visual Studio Code**: open the `MauiAspire.AppHost` folder and run the project.

1. The Aspire dashboard opens in your browser. The apps don't start automatically: from the dashboard, start the device resource you want (Windows, Mac Catalyst, iOS simulator, or, for `SampleMauiApp`, Android emulator), then tap **Load weather** in the app.

If you start an app on its own, without the AppHost, service discovery has nothing to resolve `webapi` to, and the app shows a "Couldn't reach webapi" message.

## Troubleshooting

- **The app can't reach the API**: start the app from the Aspire dashboard rather than on its own, check that `MauiProgram.cs` calls `AddServiceDefaults()`, and that the name in `https+http://webapi` matches the name in `AppHost.cs`.
- **No telemetry from iOS or Android**: make sure each device in `AppHost.cs` calls `WithOtlpDevTunnel()`.
- **The AppHost doesn't start**: check the project paths in `AppHost.cs`, and that the .NET 11 SDK, the .NET MAUI workload, and Aspire are installed.

## Styling and assets

- The XAML app uses the styles in `Resources/Styles`: color tokens with light and dark pairs in `Colors.xaml`, and implicit and named styles in `Styles.xaml`. The Blazor and HybridWebView apps use the same colors in `app.css` and follow the system light or dark theme.
- The apps use the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License), and `SampleMauiApp` also uses [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in each app's `Resources/Fonts` folder. The web pages use the system font.
- The weather images are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled with their license file, so the apps work offline.

## Learn more

- [.NET MAUI integration with Aspire](https://learn.microsoft.com/dotnet/maui/data-cloud/aspire-integration)
- [Aspire service discovery](https://learn.microsoft.com/dotnet/aspire/service-discovery/overview)
- [Aspire AppHost](https://learn.microsoft.com/dotnet/aspire/fundamentals/app-host-overview)
- [Connect to local web services from iOS simulators and Android emulators](https://learn.microsoft.com/dotnet/maui/data-cloud/local-web-services)
