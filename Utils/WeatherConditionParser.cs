public static class WeatherConditionParser
{
    private static readonly Dictionary<string, string> RussianTranslations = new Dictionary<string, string>
    {
        { "sunny", "Солнечно" },
        { "clear", "Ясно" },
        { "partly cloudy", "Переменная облачность" },
        { "cloudy", "Облачно" },
        { "overcast", "Пасмурно" },
        { "mist", "Туман" },
        { "patchy rain possible", "Возможен небольшой дождь" },
        { "patchy snow possible", "Возможен небольшой снег" },
        { "patchy sleet possible", "Возможен небольшой мокрый снег" },
        { "patchy freezing drizzle possible", "Возможна ледяная морось" },
        { "thundery outbreaks possible", "Возможны грозы" },
        { "blowing snow", "Метель" },
        { "blizzard", "Буран" },
        { "fog", "Туман" },
        { "freezing fog", "Ледяной туман" },
        { "patchy light drizzle", "Небольшая морось" },
        { "light drizzle", "Морось" },
        { "freezing drizzle", "Ледяная морось" },
        { "heavy freezing drizzle", "Сильная ледяная морось" },
        { "patchy light rain", "Небольшой дождь" },
        { "light rain", "Небольшой дождь" },
        { "moderate rain at times", "Временами умеренный дождь" },
        { "moderate rain", "Умеренный дождь" },
        { "heavy rain at times", "Временами сильный дождь" },
        { "heavy rain", "Сильный дождь" },
        { "light freezing rain", "Небольшой ледяной дождь" },
        { "moderate or heavy freezing rain", "Умеренный или сильный ледяной дождь" },
        { "light sleet", "Небольшой мокрый снег" },
        { "moderate or heavy sleet", "Умеренный или сильный мокрый снег" },
        { "patchy light snow", "Небольшой снег" },
        { "light snow", "Небольшой снег" },
        { "patchy moderate snow", "Умеренный снег" },
        { "moderate snow", "Умеренный снег" },
        { "patchy heavy snow", "Сильный снег" },
        { "heavy snow", "Сильный снег" },
        { "ice pellets", "Ледяные гранулы" },
        { "light rain shower", "Небольшой ливень" },
        { "moderate or heavy rain shower", "Умеренный или сильный ливень" },
        { "torrential rain shower", "Проливной дождь" },
        { "light sleet showers", "Небольшой ливневый мокрый снег" },
        { "moderate or heavy sleet showers", "Умеренный или сильный ливневый мокрый снег" },
        { "light snow showers", "Небольшие снежные заряды" },
        { "moderate or heavy snow showers", "Умеренные или сильные снежные заряды" },
        { "light showers of ice pellets", "Небольшой ледяной дождь" },
        { "moderate or heavy showers of ice pellets", "Умеренный или сильный ледяной дождь" },
        { "patchy light rain with thunder", "Небольшой дождь с грозой" },
        { "moderate or heavy rain with thunder", "Умеренный или сильный дождь с грозой" },
        { "patchy light snow with thunder", "Небольшой снег с грозой" },
        { "moderate or heavy snow with thunder", "Умеренный или сильный снег с грозой" }
    };

    public static string Translate(string englishCondition)
    {
        if (string.IsNullOrEmpty(englishCondition))
            return "Неизвестно";

        var trimmed = englishCondition.Trim();
        var normalized = trimmed.ToLowerInvariant();

        if (RussianTranslations.TryGetValue(normalized, out string russianTranslation))
            return russianTranslation;

        return englishCondition;
    }
}