namespace WeatherApp.Models
{
    public class WeatherData
    {
        public Location Location { get; set; }
        public CurrentWeather Current { get; set; }
        public Forecast Forecast { get; set; }
    }
}
