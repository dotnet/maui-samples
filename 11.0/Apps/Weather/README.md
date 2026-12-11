---
name: .NET MAUI - Weather App
description: WeatherApp is a sample app that retrieves weather data from OpenWeatherMap. To use this sample, you must sign up for a free API key.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: weather
---

# .NET MAUI - Weather App

WeatherApp is a sample app built with .NET Multi-platform App UI (.NET MAUI) that retrieves weather data from OpenWeatherMap with `HttpClient`, and shows it with data bindings and value converters.

![The Weather app on iOS, before and after getting the weather for Seattle, in the light theme on the left and the dark theme on the right](images/weather.png)

## What's in the sample

- **Weather request**: `MainPage.xaml.cs` builds the request URI from the city you enter, in imperial units. `RestService.cs` gets the response with `HttpClient`, and Newtonsoft.Json deserializes it into the classes in `WeatherData.cs`.
- **Data binding**: `MainPage.xaml` binds the weather view to the `WeatherData` object, and formats values with `StringFormat`. Two `IValueConverter` classes convert the data: `LongToDateTimeConverter` for the sunrise and sunset times, and `WeatherIconConverter` for the weather image.
- **Empty state**: Until there's weather data, `OnBindingContextChanged` shows a hint instead of the weather view.

## Get an API key

To use this sample, you must sign up for a free API key at [https://openweathermap.org/appid](https://openweathermap.org/appid). Paste that key into `Constants.OpenWeatherMapAPIKey` in `Weather/Constants.cs`. Until you do, the app shows an **API Key Missing** alert when you get the weather.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `Weather.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build Weather/Weather.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes. `WeatherIconConverter.cs` picks a weather image from the OpenWeatherMap icon code.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License). Its license file is in `Resources/Fonts`.
- The weather images and icons are [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License, see `Resources/Images/FluentEmoji-LICENSE.txt`).

## Learn more

- [Consume a REST-based web service](https://learn.microsoft.com/dotnet/maui/data-cloud/rest)
- [Binding value converters](https://learn.microsoft.com/dotnet/maui/fundamentals/data-binding/converters)
