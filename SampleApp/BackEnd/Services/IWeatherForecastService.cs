using SampleApp.BackEnd.Models;

namespace SampleApp.BackEnd.Services;

/// <summary>
/// Service interface for weather forecast operations
/// </summary>
public interface IWeatherForecastService : IBaseService<WeatherForecast>
{
    /// <summary>
    /// Gets a weather forecast for the next 5 days
    /// </summary>
    /// <returns>Collection of weather forecasts</returns>
    IEnumerable<WeatherForecast> GetForecast();

    /// <summary>
    /// Gets a weather forecast for a specific city for the next 5 days
    /// </summary>
    /// <param name="city">The name of the city</param>
    /// <returns>Collection of weather forecasts for the specified city</returns>
    IEnumerable<WeatherForecastByCity> GetForecastByCity(string city);
}
