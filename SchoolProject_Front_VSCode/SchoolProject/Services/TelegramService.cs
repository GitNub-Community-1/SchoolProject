using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SchoolProject.Models.DTOs;
using SchoolProject.Services.Interfaces;
using WebAPIWithJWTAndIdentity.Response;

namespace SchoolProject.Services;

public class TelegramService : ITelegramIntegrationService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<TelegramService> _logger;
    private readonly string _botToken;
    private readonly string _chatId; // ID чата/канала куда отправлять уведомления
    
    public TelegramService(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<TelegramService> logger)
    {
        _httpClient = httpClientFactory.CreateClient();
        _logger = logger;
        
        // Забираем настройки из appsettings.json
        _botToken = configuration["Telegram:BotToken"] ?? throw new Exception("Telegram BotToken not configured");
        _chatId = configuration["Telegram:NotificationChatId"] ?? throw new Exception("Telegram NotificationChatId not configured");
    }

    public async Task<Response<bool>> SendQuestionNotificationAsync(TelegramQuestionNotificationDto notification)
    {
        try
        {
            // Формируем красивое сообщение
            var message = FormatQuestionMessage(notification);
            
            // Отправляем в Telegram
            var success = await SendTelegramMessageAsync(message);
            
            if (success)
            {
                _logger.LogInformation($"Уведомление о вопросе #{notification.QuestionId} отправлено в Telegram");
                return new Response<bool>(HttpStatusCode.OK, "Уведомление отправлено", true);
            }
            else
            {
                return new Response<bool>(HttpStatusCode.InternalServerError, "Не удалось отправить уведомление", false);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка отправки уведомления в Telegram");
            return new Response<bool>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}", false);
        }
    }

    /// <summary>
    /// Форматирует сообщение для Telegram
    /// </summary>
    private string FormatQuestionMessage(TelegramQuestionNotificationDto notification)
    {
        var sb = new StringBuilder();
        
        sb.AppendLine("❓ **Новый вопрос на сайте!**");
        sb.AppendLine("");
        sb.AppendLine($"👤 **От:** {notification.SenderName} ({notification.SenderType})");
        
        if (!string.IsNullOrEmpty(notification.Category))
        {
            sb.AppendLine($"📂 **Категория:** {notification.Category}");
        }
        
        sb.AppendLine("");
        sb.AppendLine($"📝 **Вопрос:**");
        sb.AppendLine($"_{notification.QuestionText}_");
        sb.AppendLine("");
        sb.AppendLine($"🆔 ID: {notification.QuestionId}");
        sb.AppendLine($"🕐 Время: {notification.SentAt:dd.MM.yyyy HH:mm}");
        sb.AppendLine("");
        sb.AppendLine($"🔗 [Ответить на вопрос]({GetQuestionUrl(notification.QuestionId)})");
        
        return sb.ToString();
    }

    /// <summary>
    /// Отправляет сообщение в Telegram
    /// </summary>
    private async Task<bool> SendTelegramMessageAsync(string message)
    {
        try
        {
            var url = $"https://api.telegram.org/bot{_botToken}/sendMessage";
            
            var payload = new
            {
                chat_id = _chatId,
                text = message,
                parse_mode = "Markdown",
                disable_web_page_preview = true
            };
            
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync(url, content);
            
            if (response.IsSuccessStatusCode)
            {
                return true;
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Telegram API error: {error}");
                return false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка отправки в Telegram");
            return false;
        }
    }

    /// <summary>
    /// Генерирует ссылку на вопрос в админке
    /// </summary>
    private string GetQuestionUrl(int questionId)
    {
        // Тут укажи свой URL админки
        return $"https://yourschool.com/admin/questions/{questionId}";
    }
}