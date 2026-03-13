using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolProject.Models.DTOs;
using SchoolProject.Services.Interfaces;
using System.Security.Claims;
using WebAPIWithJWTAndIdentity.Response;

namespace SchoolProject.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    private int GetUserId()
    {
        return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
    }

    [HttpPost("create")]
    public async Task<ActionResult<Response<PaymentResponseDto>>> CreatePayment(PaymentRequestDto dto)
    {
        dto.UserId = GetUserId();
        var response = await _paymentService.CreatePaymentAsync(dto);
        return Ok(response);
    }

    [HttpGet("{paymentId}/status")]
    public async Task<ActionResult<Response<PaymentStatusDto>>> GetPaymentStatus(string paymentId)
    {
        var response = await _paymentService.GetPaymentStatusAsync(paymentId);
        return Ok(response);
    }

    [HttpPost("{paymentId}/cancel")]
    public async Task<ActionResult<Response<bool>>> CancelPayment(string paymentId)
    {
        var response = await _paymentService.CancelPaymentAsync(paymentId);
        return Ok(response);
    }

    [HttpPost("{paymentId}/refund")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Response<bool>>> RefundPayment(string paymentId, [FromQuery] decimal? amount = null)
    {
        var response = await _paymentService.RefundPaymentAsync(paymentId, amount);
        return Ok(response);
    }

    [HttpGet("my")]
    public async Task<ActionResult<Response<List<PaymentDto>>>> GetMyPayments()
    {
        var userId = GetUserId();
        var response = await _paymentService.GetUserPaymentsAsync(userId);
        return Ok(response);
    }

    [HttpPost("webhook/{provider}")]
    [AllowAnonymous]
    public async Task<ActionResult<Response<string>>> HandleWebhook(string provider, [FromBody] object webhookData)
    {
        var response = await _paymentService.HandleWebhookAsync(provider, webhookData);
        return Ok(response);
    }
}