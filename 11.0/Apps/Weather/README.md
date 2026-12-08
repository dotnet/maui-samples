---
name: .NET MAUI - Weather App
description: WeatherApp is a sample app that retrieves weather data from OpenWeatherMap. To use this sample, you must sign up for a free API key.
page_type: sample
languages:
- csharp
- xaml
products:
- maui
urlFragment: weather
---

# .NET MAUI - Weather App

WeatherApp is a sample app built with .NET MAUI that retrieves weather data from OpenWeatherMap.

![The Weather app on iOS, before and after getting the weather for Seattle, in the light theme on the left and the dark theme on the right](images/weather.png)

To use this sample, you must sign up for a free API key at [https://openweathermap.org/appid](https://openweathermap.org/appid). Paste that key into the `Constants.OpenWeatherMapAPIKey` property.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes. `WeatherIconConverter.cs` picks a weather image from the OpenWeatherMap icon code.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License). Its license file is in `Resources/Fonts`.
- The weather images and icons are [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License, see `Resources/Images/FluentEmoji-LICENSE.txt`).
