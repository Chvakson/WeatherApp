namespace WeatherApp.Models
{
    public class WeatherViewModel
    {
        public WeatherData WeatherData { get; set; }
        public List<HourlyForecast> HourlyForecasts { get; set; }
        public List<DailyForecast> DailyForecasts { get; set; }
        public bool HasError { get; set; }
        public string ErrorMessage { get; set; }
    }
}
