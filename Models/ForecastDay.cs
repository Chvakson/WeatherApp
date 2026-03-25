namespace WeatherApp.Models
{
    public class ForecastDay
    {
        public string Date { get; set; }

        public Day Day { get; set; }

        public List<Hour> Hour { get; set; }
    }
}
