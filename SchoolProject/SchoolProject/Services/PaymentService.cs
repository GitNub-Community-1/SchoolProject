
using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using SchoolProject.Data;
using SchoolProject.Models.DTOs;
using SchoolProject.Models.Entities;
using SchoolProject.Services.Interfaces;
using SchoolProject.Settings;

using WebAPIWithJWTAndIdentity.Response;

namespace SchoolProject.Services;

public class PaymentService : IPaymentService
{
    private readonly ApplicationDbContext _context;
    private readonly IMemoryCache _cache;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly PaymentSettings _settings;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(
        ApplicationDbContext context,
        IMemoryCache cache,
        IHttpClientFactory httpClientFactory,
        IOptions<PaymentSettings> settings,
        ILogger<PaymentService> logger)
    {
        _context = context;
        _cache = cache;
        _httpClientFactory = httpClientFactory;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<Response<PaymentResponseDto>> CreatePaymentAsync(PaymentRequestDto request)
    {
        try
        {
            // Создаём запись в БД
            var payment = new Payment
            {
                UserId = request.UserId,
                Amount = request.Amount,
                Currency = request.Currency,
                Description = request.Description,
                Type = request.Type,
                Status = "PENDING",
                CreatedAt = DateTime.UtcNow,
                OrderId = request.OrderId ?? Guid.NewGuid().ToString(),
                Metadata = request.Metadata != null ? JsonSerializer.Serialize(request.Metadata) : null
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            // Выбираем провайдера из настроек
            PaymentResponseDto response = _settings.Provider switch
            {
                "sberbank" => await CreateSberbankPayment(payment, request),
                "tinkoff" => await CreateTinkoffPayment(payment, request),
                "yookassa" => await CreateYooKassaPayment(payment, request),
                _ => CreateDummyPayment(payment, request) // Для тестов
            };

            // Обновляем PaymentId от провайдера
            payment.ProviderPaymentId = response.PaymentId;
            await _context.SaveChangesAsync();

            return new Response<PaymentResponseDto>(HttpStatusCode.OK, "Платёж создан", response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка создания платежа");
            return new Response<PaymentResponseDto>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    public async Task<Response<PaymentStatusDto>> GetPaymentStatusAsync(string paymentId)
    {
        try
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.ProviderPaymentId == paymentId || p.OrderId == paymentId);

            if (payment == null)
                return new Response<PaymentStatusDto>(HttpStatusCode.NotFound, "Платёж не найден");

            // Если статус уже финальный - возвращаем из БД
            if (payment.Status == "PAID" || payment.Status == "CANCELLED" || payment.Status == "REFUNDED")
            {
                return new Response<PaymentStatusDto>(HttpStatusCode.OK, "Success", new PaymentStatusDto
                {
                    PaymentId = payment.ProviderPaymentId ?? payment.OrderId,
                    Status = payment.Status,
                    PaidAmount = payment.Amount,
                    PaidAt = payment.PaidAt
                });
            }

            // Иначе проверяем у провайдера
            PaymentStatusDto status = _settings.Provider switch
            {
                "sberbank" => await GetSberbankStatus(payment),
                "tinkoff" => await GetTinkoffStatus(payment),
                "yookassa" => await GetYooKassaStatus(payment),
                _ => GetDummyStatus(payment)
            };

            // Обновляем статус в БД если изменился
            if (payment.Status != status.Status)
            {
                payment.Status = status.Status;
                if (status.Status == "PAID")
                {
                    payment.PaidAt = DateTime.UtcNow;
                }
                await _context.SaveChangesAsync();
            }

            return new Response<PaymentStatusDto>(HttpStatusCode.OK, "Success", status);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка проверки статуса");
            return new Response<PaymentStatusDto>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    public async Task<Response<bool>> CancelPaymentAsync(string paymentId)
    {
        try
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.ProviderPaymentId == paymentId || p.OrderId == paymentId);

            if (payment == null)
                return new Response<bool>(HttpStatusCode.NotFound, "Платёж не найден");

            if (payment.Status != "PENDING")
                return new Response<bool>(HttpStatusCode.BadRequest, "Нельзя отменить платёж в статусе " + payment.Status);

            // Отменяем у провайдера
            bool cancelled = _settings.Provider switch
            {
                "sberbank" => await CancelSberbankPayment(payment),
                "tinkoff" => await CancelTinkoffPayment(payment),
                "yookassa" => await CancelYooKassaPayment(payment),
                _ => true
            };

            if (cancelled)
            {
                payment.Status = "CANCELLED";
                await _context.SaveChangesAsync();
                return new Response<bool>(HttpStatusCode.OK, "Платёж отменён", true);
            }

            return new Response<bool>(HttpStatusCode.InternalServerError, "Не удалось отменить платёж");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка отмены платежа");
            return new Response<bool>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    public async Task<Response<bool>> RefundPaymentAsync(string paymentId, decimal? amount = null)
    {
        try
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.ProviderPaymentId == paymentId || p.OrderId == paymentId);

            if (payment == null)
                return new Response<bool>(HttpStatusCode.NotFound, "Платёж не найден");

            if (payment.Status != "PAID")
                return new Response<bool>(HttpStatusCode.BadRequest, "Можно вернуть только оплаченный платёж");

            // Возвращаем у провайдера
            bool refunded = _settings.Provider switch
            {
                "sberbank" => await RefundSberbankPayment(payment, amount),
                "tinkoff" => await RefundTinkoffPayment(payment, amount),
                "yookassa" => await RefundYooKassaPayment(payment, amount),
                _ => true
            };

            if (refunded)
            {
                payment.Status = "REFUNDED";
                await _context.SaveChangesAsync();
                return new Response<bool>(HttpStatusCode.OK, "Возврат выполнен", true);
            }

            return new Response<bool>(HttpStatusCode.InternalServerError, "Не удалось выполнить возврат");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка возврата");
            return new Response<bool>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    public async Task<Response<List<PaymentDto>>> GetUserPaymentsAsync(int userId)
    {
        var cacheKey = $"user_payments_{userId}";

        if (_cache.TryGetValue(cacheKey, out List<PaymentDto>? cached))
            return new Response<List<PaymentDto>>(HttpStatusCode.OK, "Success", cached!);

        var payments = await _context.Payments
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        var result = payments.Select(p => new PaymentDto
        {
            Id = p.Id,
            UserId = p.UserId,
            Amount = p.Amount,
            Currency = p.Currency,
            Status = p.Status,
            Description = p.Description,
            Type = p.Type,
            CreatedAt = p.CreatedAt,
            PaidAt = p.PaidAt,
            ReceiptUrl = p.ReceiptUrl
        }).ToList();

        _cache.Set(cacheKey, result, TimeSpan.FromMinutes(5));

        return new Response<List<PaymentDto>>(HttpStatusCode.OK, "Success", result);
    }

    public async Task<Response<string>> HandleWebhookAsync(string provider, object webhookData)
    {
        try
        {
            _logger.LogInformation($"Webhook от {provider}: {JsonSerializer.Serialize(webhookData)}");

            // Обрабатываем в зависимости от провайдера
            switch (provider)
            {
                case "sberbank":
                    await HandleSberbankWebhook(webhookData);
                    break;
                case "tinkoff":
                    await HandleTinkoffWebhook(webhookData);
                    break;
                case "yookassa":
                    await HandleYooKassaWebhook(webhookData);
                    break;
            }

            return new Response<string>(HttpStatusCode.OK, "Webhook обработан", "OK");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка обработки webhook");
            return new Response<string>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    #region Приватные методы для разных провайдеров

    private async Task<PaymentResponseDto> CreateSberbankPayment(Payment payment, PaymentRequestDto request)
    {
        var client = _httpClientFactory.CreateClient();
        var sber = _settings.Sberbank;

        var data = new Dictionary<string, string>
        {
            ["userName"] = sber.UserName,
            ["password"] = sber.Password,
            ["orderNumber"] = payment.OrderId,
            ["amount"] = ((int)(request.Amount * 100)).ToString(),
            ["currency"] = "643", // RUB
            ["returnUrl"] = sber.ReturnUrl,
            ["failUrl"] = sber.FailUrl,
            ["description"] = request.Description
        };

        var content = new FormUrlEncodedContent(data);
        var response = await client.PostAsync($"{sber.ApiUrl}/payment/rest/register.do", content);
        var json = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement>(json);

        return new PaymentResponseDto
        {
            PaymentId = result.GetProperty("orderId").GetString()!,
            PaymentUrl = result.GetProperty("formUrl").GetString()!,
            Amount = request.Amount,
            Status = "PENDING",
            CreatedAt = DateTime.UtcNow
        };
    }

    private async Task<PaymentResponseDto> CreateTinkoffPayment(Payment payment, PaymentRequestDto request)
    {
        var client = _httpClientFactory.CreateClient();
        var tinkoff = _settings.Tinkoff;

        var data = new
        {
            TerminalKey = tinkoff.TerminalKey,
            Amount = (int)(request.Amount * 100),
            OrderId = payment.OrderId,
            Description = request.Description,
            SuccessURL = tinkoff.ReturnUrl,
            FailURL = tinkoff.FailUrl
        };

        var json = JsonSerializer.Serialize(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await client.PostAsync($"{tinkoff.ApiUrl}/Init", content);
        var responseJson = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement>(responseJson);

        return new PaymentResponseDto
        {
            PaymentId = result.GetProperty("PaymentId").GetString()!,
            PaymentUrl = result.GetProperty("PaymentURL").GetString()!,
            Amount = request.Amount,
            Status = "PENDING",
            CreatedAt = DateTime.UtcNow
        };
    }

    private async Task<PaymentResponseDto> CreateYooKassaPayment(Payment payment, PaymentRequestDto request)
    {
        var client = _httpClientFactory.CreateClient();
        var yoo = _settings.YooKassa;

        var auth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{yoo.ShopId}:{yoo.SecretKey}"));
        client.DefaultRequestHeaders.Add("Authorization", $"Basic {auth}");

        var data = new
        {
            amount = new
            {
                value = request.Amount.ToString("F2"),
                currency = request.Currency
            },
            confirmation = new
            {
                type = "redirect",
                return_url = yoo.ReturnUrl
            },
            description = request.Description,
            metadata = new
            {
                orderId = payment.OrderId,
                userId = request.UserId
            }
        };

        var json = JsonSerializer.Serialize(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await client.PostAsync($"{yoo.ApiUrl}/payments", content);
        var responseJson = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement>(responseJson);

        return new PaymentResponseDto
        {
            PaymentId = result.GetProperty("id").GetString()!,
            PaymentUrl = result.GetProperty("confirmation").GetProperty("confirmation_url").GetString()!,
            Amount = request.Amount,
            Status = result.GetProperty("status").GetString()!,
            CreatedAt = DateTime.UtcNow
        };
    }

    private PaymentResponseDto CreateDummyPayment(Payment payment, PaymentRequestDto request)
    {
        return new PaymentResponseDto
        {
            PaymentId = $"dummy_{Guid.NewGuid()}",
            PaymentUrl = $"https://httpbin.org/anything?amount={request.Amount}&order={payment.OrderId}",
            Amount = request.Amount,
            Status = "PENDING",
            CreatedAt = DateTime.UtcNow,
            QrCode = "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg=="
        };
    }

    private async Task<PaymentStatusDto> GetSberbankStatus(Payment payment)
    {
        var client = _httpClientFactory.CreateClient();
        var sber = _settings.Sberbank;

        var data = new Dictionary<string, string>
        {
            ["userName"] = sber.UserName,
            ["password"] = sber.Password,
            ["orderId"] = payment.ProviderPaymentId!
        };

        var content = new FormUrlEncodedContent(data);
        var response = await client.PostAsync($"{sber.ApiUrl}/payment/rest/getOrderStatusExtended.do", content);
        var json = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement>(json);

        var status = result.GetProperty("orderStatus").GetInt32() switch
        {
            0 => "PENDING",
            1 => "PENDING", // Зарегистрирован
            2 => "PAID",
            3 => "CANCELLED",
            4 => "REFUNDED",
            5 => "PENDING", // Авторизован
            6 => "PENDING", // Ожидает подтверждения
            _ => "UNKNOWN"
        };

        return new PaymentStatusDto
        {
            PaymentId = payment.ProviderPaymentId!,
            Status = status,
            PaidAt = status == "PAID" ? DateTime.UtcNow : null
        };
    }

    private async Task<PaymentStatusDto> GetTinkoffStatus(Payment payment)
    {
        var client = _httpClientFactory.CreateClient();
        var tinkoff = _settings.Tinkoff;

        var data = new
        {
            TerminalKey = tinkoff.TerminalKey,
            PaymentId = payment.ProviderPaymentId
        };

        var json = JsonSerializer.Serialize(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await client.PostAsync($"{tinkoff.ApiUrl}/GetState", content);
        var responseJson = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement>(responseJson);

        return new PaymentStatusDto
        {
            PaymentId = payment.ProviderPaymentId!,
            Status = result.GetProperty("Status").GetString()!,
            PaidAmount = payment.Amount
        };
    }

    private async Task<PaymentStatusDto> GetYooKassaStatus(Payment payment)
    {
        var client = _httpClientFactory.CreateClient();
        var yoo = _settings.YooKassa;

        var auth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{yoo.ShopId}:{yoo.SecretKey}"));
        client.DefaultRequestHeaders.Add("Authorization", $"Basic {auth}");

        var response = await client.GetAsync($"{yoo.ApiUrl}/payments/{payment.ProviderPaymentId}");
        var json = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement>(json);

        return new PaymentStatusDto
        {
            PaymentId = payment.ProviderPaymentId!,
            Status = result.GetProperty("status").GetString()!,
            PaidAmount = payment.Amount
        };
    }

    private PaymentStatusDto GetDummyStatus(Payment payment)
    {
        // Для теста: через 30 секунд помечаем как оплаченный
        if (DateTime.UtcNow > payment.CreatedAt.AddSeconds(30))
        {
            return new PaymentStatusDto
            {
                PaymentId = payment.ProviderPaymentId ?? payment.OrderId,
                Status = "PAID",
                PaidAmount = payment.Amount,
                PaidAt = DateTime.UtcNow
            };
        }

        return new PaymentStatusDto
        {
            PaymentId = payment.ProviderPaymentId ?? payment.OrderId,
            Status = "PENDING"
        };
    }

    private Task<bool> CancelSberbankPayment(Payment payment) => Task.FromResult(true);
    private Task<bool> CancelTinkoffPayment(Payment payment) => Task.FromResult(true);
    private Task<bool> CancelYooKassaPayment(Payment payment) => Task.FromResult(true);
    private Task<bool> RefundSberbankPayment(Payment payment, decimal? amount) => Task.FromResult(true);
    private Task<bool> RefundTinkoffPayment(Payment payment, decimal? amount) => Task.FromResult(true);
    private Task<bool> RefundYooKassaPayment(Payment payment, decimal? amount) => Task.FromResult(true);
    private Task HandleSberbankWebhook(object data) => Task.CompletedTask;
    private Task HandleTinkoffWebhook(object data) => Task.CompletedTask;
    private Task HandleYooKassaWebhook(object data) => Task.CompletedTask;

    #endregion
}

