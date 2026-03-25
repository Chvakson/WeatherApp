using System;

namespace WeatherApp.Services
{
    public static class UnitConverter
    {
        public static double KmhToMs(double kmh)
        {
            return Math.Round(kmh / 3.6, 1);
        }

        public static string TranslateWindDirection(string direction)
        {
            if (string.IsNullOrEmpty(direction))
                return "";

            return direction.ToUpper() switch
            {
                "N" => "С",
                "NNE" => "ССВ",
                "NE" => "СВ",
                "ENE" => "ВСВ",
                "E" => "В",
                "ESE" => "ВЮВ",
                "SE" => "ЮВ",
                "SSE" => "ЮЮВ",
                "S" => "Ю",
                "SSW" => "ЮЮЗ",
                "SW" => "ЮЗ",
                "WSW" => "ЗЮЗ",
                "W" => "З",
                "WNW" => "ЗСЗ",
                "NW" => "СЗ",
                "NNW" => "ССЗ",
                _ => direction
            };
        }

        public static string GetPressureString(double mb)
        {
            var mmHg = Math.Round(mb * 0.75006);
            return $"{mmHg} мм рт. ст.";
        }
    }
}