using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Staxs.Wallet.Application.DTOs.Conversion;
using Staxs.Wallet.Application.Services;
using System.Security.Claims;

namespace Staxs.Wallet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ConversionsController : ControllerBase
{
    private readonly IConversionService _conversionService;
    private readonly IValidator<ConversionRequest> _conversionValidator;

    public ConversionsController(
        IConversionService conversionService,
        IValidator<ConversionRequest> conversionValidator)
    {
        _conversionService = conversionService;
        _conversionValidator = conversionValidator;
    }

    [HttpPost]
    public async Task<ActionResult<ConversionResponse>> ConvertCurrency([FromBody] ConversionRequest request)
    {
        // Validate request
        var validationResult = await _conversionValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        // Get current user ID from JWT claims
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized("Invalid user token");
        }

        // Process conversion
        var response = await _conversionService.ConvertCurrencyAsync(userId, request);
        return Ok(response);
    }

    [HttpGet("rate")]
    public async Task<ActionResult<decimal>> GetExchangeRate([FromQuery] string fromCurrency, [FromQuery] string toCurrency)
    {
        if (string.IsNullOrEmpty(fromCurrency) || string.IsNullOrEmpty(toCurrency))
        {
            return BadRequest("Both fromCurrency and toCurrency are required");
        }

        var rate = await _conversionService.GetExchangeRateAsync(fromCurrency, toCurrency);
        return Ok(rate);
    }
}