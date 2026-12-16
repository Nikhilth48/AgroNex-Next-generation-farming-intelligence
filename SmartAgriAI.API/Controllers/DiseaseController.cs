
using Microsoft.AspNetCore.Mvc;
using SmartAgriAI.API.Services;

namespace SmartAgriAI.API.Controllers;

[ApiController]
[Route("api/disease")]
public class DiseaseController : ControllerBase
{
    private readonly DiseaseDetectionService _diseaseService;

    public DiseaseController(DiseaseDetectionService diseaseService)
    {
        _diseaseService = diseaseService;
    }

    // POST: api/disease/detect
    [HttpPost("detect")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> DetectDisease(
        [FromForm] IFormFile? image)
    {
        if (image == null || image.Length == 0)
        {
            return BadRequest(new
            {
                success = false,
                message = "Please upload an image."
            });
        }

        // Current mock service does not inspect image contents.
        var result = await _diseaseService.DetectDiseaseAsync(image.FileName);

        return Ok(result);
    }
}
