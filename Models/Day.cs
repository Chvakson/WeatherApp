using System.Text.Json.Serialization;

namespace WeatherApp.Models
{
    public class Day
    {
        [JsonPropertyName("maxtemp_c")]
        public double MaxTempC { get; set; }

        [JsonPropertyName("mintemp_c")]
        public double MinTempC { get; set; }

        [JsonPropertyName("avghumidity")]
        public int AvgHumidity { get; set; }

        public Condition Condition { get; set; }

        [JsonPropertyName("uv")]
        public double Uv { get; set; }
    }
}
