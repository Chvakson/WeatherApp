namespace WeatherApp.Models
{
    public class HourlyForecast
    {
        public string Time { get; set; }
        public double TempC { get; set; }
        public string ConditionText { get; set; }
        public string ConditionIcon { get; set; }
        public int Humidity { get; set; }
        public int ChanceOfRain { get; set; }
    }
}
