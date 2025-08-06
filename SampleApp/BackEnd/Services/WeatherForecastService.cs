using SampleApp.BackEnd.Exceptions;
using SampleApp.BackEnd.Models;

namespace SampleApp.BackEnd.Services;

/// <summary>
/// Implementation of weather forecast service
/// </summary>
public class WeatherForecastService : IWeatherForecastService
{
    private static readonly string[] Summaries = 
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", 
        "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    private readonly List<WeatherForecast> _forecasts = new();

    public IEnumerable<WeatherForecast> GetAll() => _forecasts;

    public WeatherForecast? GetById(int id) => 
        _forecasts.FirstOrDefault(f => f.Id == id);

    public void Create(WeatherForecast entity)
    {
        if (_forecasts.Any(f => f.Id == entity.Id))
            throw new ValidationException("Forecast with this ID already exists");

        _forecasts.Add(entity);
    }

    public bool Update(WeatherForecast entity)
    {
        var index = _forecasts.FindIndex(f => f.Id == entity.Id);
        if (index == -1)
            return false;

        _forecasts[index] = entity;
        return true;
    }

    public bool Delete(int id)
    {
        var forecast = _forecasts.FirstOrDefault(f => f.Id == id);
        if (forecast == null)
            return false;

        return _forecasts.Remove(forecast);
    }

    public bool Exists(int id) => 
        _forecasts.Any(f => f.Id == id);

    public IEnumerable<WeatherForecast> GetForecast()
    {
        return Enumerable.Range(1, 5).Select(index =>
            new WeatherForecast
            (
                index,  // Using index as Id
                DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                Random.Shared.Next(-20, 55),
                Summaries[Random.Shared.Next(Summaries.Length)]
            )).ToArray();
    }

    public IEnumerable<WeatherForecastByCity> GetForecastByCity(string city)
    {
        if (string.IsNullOrWhiteSpace(city))
            throw new ValidationException("City name cannot be empty");

        return Enumerable.Range(1, 5).Select(index =>
            new WeatherForecastByCity
            (
                city,
                DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                Random.Shared.Next(-20, 55),
                Summaries[Random.Shared.Next(Summaries.Length)]
            )).ToArray();
    }
}
