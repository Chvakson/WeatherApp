namespace WeatherApp.Models
{
    public class DailyForecast
    {
        public string Date { get; set; }
        public string DayOfWeek { get; set; }
        public double MaxTempC { get; set; }
        public double MinTempC { get; set; }
        public string ConditionText { get; set; }
        public string ConditionIcon { get; set; }
        public int AvgHumidity { get; set; }
        public double Uv { get; set; }
    }
}
