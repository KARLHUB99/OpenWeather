using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace OpenWeatherLib.Logging
{
    public static class WeatherLogging
    {
        public static IServiceCollection AddWeatherLogging(this IServiceCollection services)
        {
            services.AddLogging(config =>
            {
                config.AddConsole();
                config.SetMinimumLevel(LogLevel.Information);
            });

            return services;
        }
    }
}
