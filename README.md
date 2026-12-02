# WeatherApp

Учебное ASP.NET Core MVC-приложение: виджет погоды для Москвы через [WeatherAPI](https://www.weatherapi.com/).

Показывает текущую погоду, почасовой и трёхдневный прогноз. Тексты условий частично переводятся на русский (`WeatherConditionParser`).

## Стек

- .NET 10 / ASP.NET Core MVC
- HttpClient + JSON API WeatherAPI

## Запуск

1. В `appsettings.json` укажите свой ключ:

```json
"WeatherApi": {
  "Key": "YOUR_API_KEY",
  "Url": "http://api.weatherapi.com/v1/"
}
```

2. Запустите:

```bash
dotnet run --project WeatherApp.csproj
```

Город сейчас захардкожен как `Moscow` в `WeatherController`.
