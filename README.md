# WeatherApp

Учебный виджет погоды на ASP.NET Core MVC: текущая погода, почасовой и 3-дневный прогноз для Москвы через [WeatherAPI](https://www.weatherapi.com/). Условия частично переводятся на русский.

<!-- Скриншот: положите файл и раскомментируйте строку ниже -->
<!-- ![WeatherApp](docs/screenshot.png) -->

> 📷 **Скриншот:** в репозитории пока нет готового превью UI. Добавьте `docs/screenshot.png` (виджет на странице) и раскомментируйте картинку выше.

## Стек

| | |
| --- | --- |
| Runtime | .NET 10 |
| UI | ASP.NET Core MVC + Razor |
| API | WeatherAPI (`current` + `forecast`) |

## Запуск

1. Ключ в `appsettings.json` (свой, не коммитьте секреты в публичные форки):

```json
"WeatherApi": {
  "Key": "YOUR_API_KEY",
  "Url": "http://api.weatherapi.com/v1/"
}
```

2. Запуск:

```bash
dotnet run --project WeatherApp.csproj
```

Город сейчас захардкожен как `Moscow` в `WeatherController`.

## Структура

- `Controllers/` — `WeatherController` (Index + partial Refresh)
- `Services/` — HTTP-клиент к WeatherAPI
- `Views/` — разметка виджета
- `Utils/` — перевод условий, конвертеры
