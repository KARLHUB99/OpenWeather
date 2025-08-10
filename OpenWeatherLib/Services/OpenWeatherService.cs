using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Serialization;
using OpenWeatherLib.Models;
using Microsoft.Extensions.Configuration;

namespace OpenWeatherLib
{
    public class OpenWeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public OpenWeatherService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["OpenWeather:ApiKey"]
                      ?? throw new ArgumentNullException("API Key not found in configuration.");
        }

        public async Task<CurrentWeatherJsonModel?> GetWeatherJsonAsync(string city)
        {
            var url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={_apiKey}";
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode) return null;

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<CurrentWeatherJsonModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<CurrentWeatherXmlModel?> GetWeatherXmlAsync(string city)
        {
            var url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&mode=xml&appid={_apiKey}";
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode) return null;

            var stream = await response.Content.ReadAsStreamAsync();
            var serializer = new XmlSerializer(typeof(CurrentWeatherXmlModel));
            return serializer.Deserialize(stream) as CurrentWeatherXmlModel;
        }
    }
}
