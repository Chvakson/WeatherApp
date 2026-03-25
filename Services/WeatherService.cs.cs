using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using WeatherApp.Models;

namespace WeatherApp.Services
{
    public interface IWeatherService
    {
        Task<WeatherViewModel> GetWeatherAsync(string city);
    }

    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _baseUrl;

        public WeatherService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["WeatherApi:Key"];
            _baseUrl = configuration["WeatherApi:Url"];
        }

        public async Task<WeatherViewModel> GetWeatherAsync(string city)
        {
            var viewModel = new WeatherViewModel();

            try
            {
                // Текущая погода
                var currentUrl = $"{_baseUrl}current.json?key={_apiKey}&q={city}";
                var currentResponse = await _httpClient.GetStringAsync(currentUrl);
                var weatherData = JsonSerializer.Deserialize<WeatherData>(currentResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (weatherData?.Current?.Condition != null)
                {
                    weatherData.Current.Condition.Text = WeatherConditionParser.Translate(weatherData.Current.Condition.Text);
                }

                // На 3 дня
                var forecastUrl = $"{_baseUrl}forecast.json?key={_apiKey}&q={city}&days=3";
                var forecastResponse = await _httpClient.GetStringAsync(forecastUrl);
                var forecastData = JsonSerializer.Deserialize<WeatherData>(forecastResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (forecastData?.Forecast?.ForecastDays != null)
                {
                    weatherData.Forecast = forecastData.Forecast;
                }

                weatherData.Location = forecastData?.Location ?? weatherData.Location;

                viewModel.WeatherData = weatherData;
                viewModel.HourlyForecasts = ProcessHourlyForecast(forecastData?.Forecast?.ForecastDays);
                viewModel.DailyForecasts = ProcessDailyForecast(forecastData?.Forecast?.ForecastDays);
                viewModel.HasError = false;
            }
            catch (Exception ex)
            {
                viewModel.HasError = true;
                viewModel.ErrorMessage = "Не удалось загрузить данные о погоде. Проверьте подключение к интернету и попробуйте снова.";
                Console.WriteLine($"Error: {ex.Message}");
            }

            return viewModel;
        }

        private List<HourlyForecast> ProcessHourlyForecast(List<ForecastDay> forecastDays)
        {
            var hourlyForecasts = new List<HourlyForecast>();

            if (forecastDays == null || forecastDays.Count == 0)
                return hourlyForecasts;

            var now = DateTime.Now;
            var currentDayForecast = forecastDays[0];

            foreach (var hour in currentDayForecast.Hour)
            {
                if (DateTime.TryParse(hour.Time, out DateTime hourTime))
                {
                    if (hourTime > now)
                    {
                        hourlyForecasts.Add(MapToHourlyForecast(hour));
                    }
                }
            }

            if (forecastDays.Count > 1)
            {
                var nextDayForecast = forecastDays[1];
                foreach (var hour in nextDayForecast.Hour)
                {
                    hourlyForecasts.Add(MapToHourlyForecast(hour));
                }
            }

            return hourlyForecasts;
        }

        private HourlyForecast MapToHourlyForecast(Hour hour)
        {
            return new HourlyForecast
            {
                Time = DateTime.TryParse(hour.Time, out DateTime time) ? time.ToString("HH:mm") : hour.Time,
                TempC = hour.TempC,
                ConditionText = WeatherConditionParser.Translate(hour.Condition?.Text),
                ConditionIcon = hour.Condition?.Icon,
                Humidity = hour.Humidity,
                ChanceOfRain = hour.ChanceOfRain
            };
        }

        private List<DailyForecast> ProcessDailyForecast(List<ForecastDay> forecastDays)
        {
            var dailyForecasts = new List<DailyForecast>();

            if (forecastDays == null)
                return dailyForecasts;

            foreach (var day in forecastDays)
            {
                dailyForecasts.Add(new DailyForecast
                {
                    Date = DateTime.TryParse(day.Date, out DateTime date) ? date.ToString("dd.MM.yyyy") : day.Date,
                    DayOfWeek = DateTime.TryParse(day.Date, out DateTime dayOfWeek) ?
                        GetRussianDayOfWeek(dayOfWeek.DayOfWeek) : "",
                    MaxTempC = day.Day?.MaxTempC ?? 0,
                    MinTempC = day.Day?.MinTempC ?? 0,
                    ConditionText = WeatherConditionParser.Translate(day.Day?.Condition?.Text),
                    ConditionIcon = day.Day?.Condition?.Icon,
                    AvgHumidity = day.Day?.AvgHumidity ?? 0,
                    Uv = day.Day?.Uv ?? 0
                });
            }

            return dailyForecasts;
        }

        private string GetRussianDayOfWeek(DayOfWeek dayOfWeek)
        {
            return dayOfWeek switch
            {
                DayOfWeek.Monday => "ПН",
                DayOfWeek.Tuesday => "ВТ",
                DayOfWeek.Wednesday => "СР",
                DayOfWeek.Thursday => "ЧТ",
                DayOfWeek.Friday => "ПТ",
                DayOfWeek.Saturday => "СБ",
                DayOfWeek.Sunday => "ВС",
                _ => ""
            };
        }
    }
}