using OpenWeatherLib.Models;

namespace OpenWeatherLib
{
    public interface IWeatherService
    {
        Task<CurrentWeatherJsonModel?> GetWeatherJsonAsync(string city);
        Task<CurrentWeatherXmlModel?> GetWeatherXmlAsync(string city);
    }
}

