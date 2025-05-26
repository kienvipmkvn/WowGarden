using WeatherService.API.Models;

namespace WeatherService.API.Services;

public interface IWeatherGenerator
{
    WeatherData GenerateWeather(Guid userId);
}

public class WeatherGenerator : IWeatherGenerator
{
    private readonly Random _random = new();

    public WeatherData GenerateWeather(Guid userId)
    {
        return new WeatherData
        {
            UserId = userId,
            Date = DateTime.UtcNow,
            Sunlight = _random.Next(0, 101),
            Rain = _random.Next(0, 101),
            Temperature = _random.Next(-10, 35) // Reasonable temperature range in Celsius
        };
    }
} 