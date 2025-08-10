using System.Collections.Generic;

namespace OpenWeatherLib.Models
{
    public class CurrentWeatherJsonModel
    {
        public MainInfo? Main { get; set; }
        public List<WeatherInfo>? Weather { get; set; }
        public string? Name { get; set; }
    }

    public class MainInfo
    {
        public double Temp { get; set; }
    }

    public class WeatherInfo
    {
        public string? Description { get; set; }
    }
}
