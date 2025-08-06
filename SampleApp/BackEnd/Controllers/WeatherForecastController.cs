using Microsoft.AspNetCore.Mvc;
using SampleApp.BackEnd.Exceptions;
using SampleApp.BackEnd.Models;
using SampleApp.BackEnd.Services;

namespace SampleApp.BackEnd.Controllers;

/// <summary>
/// Controller for weather forecast operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class WeatherForecastController : ControllerBase
{
    private readonly IWeatherForecastService _weatherForecastService;

    public WeatherForecastController(IWeatherForecastService weatherForecastService)
    {
        _weatherForecastService = weatherForecastService;
    }

    /// <summary>
    /// Gets all stored weather forecasts
    /// </summary>
    /// <returns>Collection of all weather forecasts</returns>
    [HttpGet("all")]
    [ProducesResponseType(typeof(IEnumerable<WeatherForecast>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<WeatherForecast>> GetAll()
    {
        return Ok(_weatherForecastService.GetAll());
    }

    /// <summary>
    /// Gets a specific weather forecast by ID
    /// </summary>
    /// <param name="id">Forecast ID</param>
    /// <returns>Weather forecast if found</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(WeatherForecast), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<WeatherForecast> GetById(int id)
    {
        var forecast = _weatherForecastService.GetById(id);
        if (forecast == null)
            throw new NotFoundException($"Weather forecast with ID {id} not found");

        return Ok(forecast);
    }

    /// <summary>
    /// Gets weather forecast for the next 5 days
    /// </summary>
    /// <returns>Array of weather forecasts</returns>
    [HttpGet("forecast")]
    [ProducesResponseType(typeof(IEnumerable<WeatherForecast>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<WeatherForecast>> GetForecast()
    {
        return Ok(_weatherForecastService.GetForecast());
    }

    /// <summary>
    /// Gets weather forecast for a specific city
    /// </summary>
    /// <param name="city">City name</param>
    /// <returns>Array of weather forecasts for the city</returns>
    [HttpGet("city/{city}")]
    [ProducesResponseType(typeof(IEnumerable<WeatherForecastByCity>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<IEnumerable<WeatherForecastByCity>> GetByCity(string city)
    {
        try
        {
            return Ok(_weatherForecastService.GetForecastByCity(city));
        }
        catch (ValidationException ex)
        {
            throw new ValidationException($"Invalid city parameter: {ex.Message}");
        }
    }

    /// <summary>
    /// Creates a new weather forecast
    /// </summary>
    /// <param name="forecast">The forecast to create</param>
    /// <returns>Created forecast</returns>
    [HttpPost]
    [ProducesResponseType(typeof(WeatherForecast), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<WeatherForecast> Create(WeatherForecast forecast)
    {
        _weatherForecastService.Create(forecast);
        return CreatedAtAction(nameof(GetById), new { id = forecast.Id }, forecast);
    }

    /// <summary>
    /// Updates an existing weather forecast
    /// </summary>
    /// <param name="id">Forecast ID</param>
    /// <param name="forecast">Updated forecast data</param>
    /// <returns>No content if successful</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update(int id, WeatherForecast forecast)
    {
        if (id != forecast.Id)
            throw new ValidationException("ID in URL does not match ID in forecast object");

        if (!_weatherForecastService.Update(forecast))
            throw new NotFoundException($"Weather forecast with ID {id} not found");

        return NoContent();
    }

    /// <summary>
    /// Deletes a weather forecast
    /// </summary>
    /// <param name="id">Forecast ID to delete</param>
    /// <returns>No content if successful</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        if (!_weatherForecastService.Delete(id))
            throw new NotFoundException($"Weather forecast with ID {id} not found");

        return NoContent();
    }
}
