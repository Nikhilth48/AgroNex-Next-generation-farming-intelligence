
using Microsoft.AspNetCore.Mvc;
using SmartAgriAI.API.Services;

namespace SmartAgriAI.API.Controllers;

[ApiController]
[Route("api/market")]
public class MarketController : ControllerBase
{
    private readonly MarketService _marketService;

    public MarketController(MarketService marketService)
    {
        _marketService = marketService;
    }

    // GET: api/market
    [HttpGet]
    public IActionResult GetMarketPrices(
        [FromQuery] string? crop = null)
    {
        var result = _marketService.GetMarketPrices(crop);

        return Ok(result);
    }
}
