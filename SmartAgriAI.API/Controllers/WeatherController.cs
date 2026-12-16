
using Microsoft.AspNetCore.Mvc;
using SmartAgriAI.API.Services;

namespace SmartAgriAI.API.Controllers;

[ApiController]
[Route("api/weather")]
public class WeatherController : ControllerBase
{
    private readonly WeatherService _weatherService;

    public WeatherController(WeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    [HttpGet]
    public IActionResult GetWeather(
        [FromQuery] double latitude,
        [FromQuery] double longitude)
    {
        var result = _weatherService.GetWeatherData(
            latitude, longitude);

        return Ok(result);
    }
}
