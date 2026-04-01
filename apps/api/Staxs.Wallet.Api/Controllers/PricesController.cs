using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Staxs.Wallet.Application.Services;

namespace Staxs.Wallet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PricesController : ControllerBase
{
    private readonly IPriceService _priceService;

    public PricesController(IPriceService priceService)
    {
        _priceService = priceService;
    }

    [HttpGet("history")]
    public async Task<ActionResult<List<PriceHistoryPoint>>> GetPriceHistory(
        [FromQuery] string coinId = "bitcoin",
        [FromQuery] string vsCurrency = "usd", 
        [FromQuery] int days = 7)
    {
        if (days <= 0 || days > 365)
        {
            return BadRequest("Days must be between 1 and 365");
        }

        var history = await _priceService.GetPriceHistoryAsync(coinId, vsCurrency, days);
        return Ok(history);
    }

    [HttpGet("current")]
    public async Task<ActionResult<Dictionary<string, decimal>>> GetCurrentPrices()
    {
        var prices = await _priceService.GetCurrentPricesAsync();
        return Ok(prices);
    }

    [HttpPost("cache-history")]
    public async Task<ActionResult> CachePriceHistory(
        [FromQuery] string coinId = "bitcoin",
        [FromQuery] string vsCurrency = "usd", 
        [FromQuery] int days = 7)
    {
        if (days <= 0 || days > 365)
        {
            return BadRequest("Days must be between 1 and 365");
        }

        await _priceService.CachePriceHistoryAsync(coinId, vsCurrency, days);
        return Ok(new { message = "Price history caching initiated" });
    }
}