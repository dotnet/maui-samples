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

WeatherApp is a sample app built with .NET MAUI that retrieves weather data from OpenWeatherMap. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/weather-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/weather-light.png">
  <img alt="The Weather app on iOS, before and after getting the weather for Seattle" src="images/weather-light.png">
</picture>

To use this sample, you must sign up for a free API key at [https://openweathermap.org/appid](https://openweathermap.org/appid). Paste that key into the `Constants.OpenWeatherMapAPIKey` property.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes. `WeatherIconConverter.cs` picks a weather image from the OpenWeatherMap icon code.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License). Its license file is in `Resources/Fonts`.
- The weather images and icons are [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License, see `Resources/Images/FluentEmoji-LICENSE.txt`).
