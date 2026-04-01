using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Staxs.Wallet.Application.DTOs.Payment;
using Staxs.Wallet.Application.Services;
using System.Security.Claims;

namespace Staxs.Wallet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly IValidator<SendMoneyRequest> _sendMoneyValidator;

    public PaymentsController(
        IPaymentService paymentService,
        IValidator<SendMoneyRequest> sendMoneyValidator)
    {
        _paymentService = paymentService;
        _sendMoneyValidator = sendMoneyValidator;
    }

    [HttpPost("send")]
    public async Task<ActionResult<SendMoneyResponse>> SendMoney([FromBody] SendMoneyRequest request)
    {
        // Validate request
        var validationResult = await _sendMoneyValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        // Get current user ID from JWT claims
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null || !Guid.TryParse(userIdClaim, out var senderId))
        {
            return Unauthorized("Invalid user token");
        }

        // Process payment
        var response = await _paymentService.SendMoneyAsync(senderId, request);
        return Ok(response);
    }

    [HttpGet("history")]
    public async Task<ActionResult<List<PaymentHistoryItem>>> GetPaymentHistory()
    {
        // Get current user ID from JWT claims
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized("Invalid user token");
        }

        var history = await _paymentService.GetPaymentHistoryAsync(userId);
        return Ok(history);
    }
}