
using Microsoft.AspNetCore.Mvc;
using FarmAI.Api.Models;
using FarmAI.Api.Services;

namespace FarmAI.Api.Controllers;

[ApiController]
[Route("api/crop-recommendation")]
public class CropRecommendationController : ControllerBase
{
    private readonly CropRecommendationService _service;

    public CropRecommendationController(
        CropRecommendationService service)
    {
        _service = service;
    }

    [HttpPost]
    public IActionResult Recommend([FromBody] CropRequest request)
    {
        var result = _service.GetRecommendations(request);

        return Ok(result);
    }
}
