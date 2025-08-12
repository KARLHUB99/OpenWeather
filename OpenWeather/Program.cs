using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenWeatherLib;
using OpenWeatherLib.Logging;
using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    private static IWeatherService _weatherService = default!;
    private static ILogger<Program> _logger = default!;


    static async Task Main(string[] args)
    {
        var serviceProvider = ConfigureServices();
        _weatherService = serviceProvider.GetRequiredService<IWeatherService>();
        _logger = serviceProvider.GetRequiredService<ILogger<Program>>();

        await RunAsync();
    }

    private static ServiceProvider ConfigureServices()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        return new ServiceCollection()
            .AddSingleton<IConfiguration>(configuration)
            .AddWeatherLogging()
            .AddHttpClient<IWeatherService, OpenWeatherService>()
            .Services
            .BuildServiceProvider();
    }

    private static async Task RunAsync()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Weather Forecast Application ===");
            Console.WriteLine("Choose output format:");
            Console.WriteLine("  1 - JSON");
            Console.WriteLine("  2 - XML");
            Console.WriteLine("  Q - Quit");
            Console.Write("\nYour choice: ");
            var choice = Console.ReadLine()?.Trim().ToUpper();

            if (choice == "Q")
            {
                Console.WriteLine("\nThank you for using the Weather Forecast App. Till next time!");
                break;
            }

            if (choice != "1" && choice != "2")
            {
                Console.WriteLine("\nInvalid choice. Please select 1, 2, or Q.");
                await PauseAsync();
                continue;
            }

            Console.Write("\nEnter city name: ");
            var city = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(city))
            {
                Console.WriteLine("\nCity name cannot be empty.");
                await PauseAsync();
                continue;
            }

            try
            {
                Console.WriteLine("\nFetching weather data...");
                switch (choice)
                {
                    case "1":
                        await DisplayJsonWeatherAsync(city);
                        break;
                    case "2":
                        await DisplayXmlWeatherAsync(city);
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving weather data for {City}", city);
                Console.WriteLine("\nAn error occurred while fetching the weather data. Please try again.");
            }

            await PauseAsync();
        }
    }

    private static async Task DisplayJsonWeatherAsync(string city)
    {
        var result = await _weatherService.GetWeatherJsonAsync(city);

        if (result?.Main != null
            && result.Weather is { Count: > 0 }
            && !string.IsNullOrWhiteSpace(result.Weather[0]?.Description))
        {
            var cityName = string.IsNullOrEmpty(result.Name) ? "Unknown" : result.Name;
            var description = result.Weather[0].Description!;
            PrintWeatherResult(cityName, result.Main.Temp, description);
        }
        else
        {
            Console.WriteLine("\nWeather data not available for the specified city.");
        }
    }


    private static async Task DisplayXmlWeatherAsync(string city)
    {
        var result = await _weatherService.GetWeatherXmlAsync(city);

        if (result?.Temperature != null
            && !string.IsNullOrEmpty(result.Weather?.Value))
        {
            var cityName = string.IsNullOrEmpty(result.City?.Name) ? "Unknown" : result.City.Name;
            PrintWeatherResult(cityName, result.Temperature.Value, result.Weather.Value);
        }
        else
        {
            Console.WriteLine("\nWeather data not available for the specified city.");
        }
    }


    private static void PrintWeatherResult(string? cityName, double kelvinTemp, string weatherDescription)
    {
        Console.WriteLine("\n-------------------------------------");
        Console.WriteLine($"Weather Report for: {cityName ?? "Unknown"}");
        Console.WriteLine("-------------------------------------");
        Console.WriteLine($"Temperature: {ConvertKelvinToCelsius(kelvinTemp):F1}°C / {ConvertKelvinToFahrenheit(kelvinTemp):F1}°F");
        Console.WriteLine($"Conditions: {weatherDescription}");
        Console.WriteLine("-------------------------------------\n");
    }

    private static double ConvertKelvinToCelsius(double kelvin) => kelvin - 273.15;
    private static double ConvertKelvinToFahrenheit(double kelvin) => (kelvin - 273.15) * 9 / 5 + 32;

    private static async Task PauseAsync()
    {
        Console.WriteLine("Press any key to continue...");
        await Task.Run(() => Console.ReadKey(true));
    }
}
