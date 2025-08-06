namespace SampleApp.BackEnd.Models;

/// <summary>
/// Represents a weather forecast
/// </summary>
/// <param name="Id">Unique identifier for the forecast</param>
/// <param name="Date">The date of the forecast</param>
/// <param name="TemperatureC">Temperature in Celsius</param>
/// <param name="Summary">Weather description</param>
public record WeatherForecast(int Id, DateOnly Date, int TemperatureC, string? Summary)
{
    /// <summary>
    /// Gets the temperature in Fahrenheit
    /// </summary>
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
