
using Microsoft.AspNetCore.Mvc;
using SmartAgriAI.API.Services;

namespace SmartAgriAI.API.Controllers;

[ApiController]
[Route("api/soil")]
public class SoilController : ControllerBase
{
    private readonly SoilService _soilService;

    public SoilController(SoilService soilService)
    {
        _soilService = soilService;
    }

    // GET: api/soil?latitude=31&longitude=75
    [HttpGet]
    public async Task<IActionResult> GetSoilData(
        [FromQuery] double latitude,
        [FromQuery] double longitude)
    {
        var result = await _soilService.GetSoilData(
            latitude, longitude);

        return Ok(result);
    }

    // GET: api/soil/rotation-history?latitude=31&longitude=75
    [HttpGet("rotation-history")]
    public IActionResult GetCropRotationHistory(
        [FromQuery] double latitude,
        [FromQuery] double longitude)
    {
        var result = _soilService.GetCropRotationHistory(
            latitude, longitude);

        return Ok(result);
    }
}
