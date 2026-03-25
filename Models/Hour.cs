using System.Text.Json.Serialization;

namespace WeatherApp.Models
{
    public class Hour
    {
        public string Time { get; set; }

        [JsonPropertyName("temp_c")]
        public double TempC { get; set; }

        public Condition Condition { get; set; }

        [JsonPropertyName("humidity")]
        public int Humidity { get; set; }

        [JsonPropertyName("chance_of_rain")]
        public int ChanceOfRain { get; set; }
    }
}
