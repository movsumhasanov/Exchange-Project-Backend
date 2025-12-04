using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExchangeController : ControllerBase
{
    private readonly IExchangeService _exchangeService;

    public ExchangeController(IExchangeService exchangeService)
    {
        _exchangeService = exchangeService;
    }

    [HttpGet("rate/{currencyCode}")]
    public async Task<IActionResult> GetRate(string currencyCode)
    {
        var rate = await _exchangeService.GetCurrentRateAsync(currencyCode);
        return Ok(new { Currency = currencyCode, Rate = rate });
    }

    [HttpPost("buy")]
    public async Task<IActionResult> Buy([FromBody] ExchangeRequest request)
    {
        var success = await _exchangeService.BuyCurrencyAsync(request.UserId, request.CurrencyCode, request.Amount);
        if (!success) return BadRequest("Insufficient balance.");
        return Ok("Currency bought successfully.");
    }

    [HttpPost("sell")]
    public async Task<IActionResult> Sell([FromBody] ExchangeRequest request)
    {
        var success = await _exchangeService.SellCurrencyAsync(request.UserId, request.CurrencyCode, request.Amount);
        if (!success) return BadRequest("Insufficient wallet balance.");
        return Ok("Currency sold successfully.");
    }
}
