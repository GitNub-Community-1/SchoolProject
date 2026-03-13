using SchoolProject.Models.DTOs;
using WebAPIWithJWTAndIdentity.Response;

namespace SchoolProject.Services.Interfaces;

public interface IPaymentService
{
    // Создание платежа
    Task<Response<PaymentResponseDto>> CreatePaymentAsync(PaymentRequestDto request);
    
    // Проверка статуса
    Task<Response<PaymentStatusDto>> GetPaymentStatusAsync(string paymentId);
    
    // Отмена платежа
    Task<Response<bool>> CancelPaymentAsync(string paymentId);
    
    // Возврат средств
    Task<Response<bool>> RefundPaymentAsync(string paymentId, decimal? amount = null);
    
    // Получение списка платежей пользователя
    Task<Response<List<PaymentDto>>> GetUserPaymentsAsync(int userId);
    
    // Webhook для приёма уведомлений от банка
    Task<Response<string>> HandleWebhookAsync(string provider, object webhookData);
}
