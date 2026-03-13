using SchoolProject.Models.DTOs;
using WebAPIWithJWTAndIdentity.Response;

namespace SchoolProject.Services.Interfaces;

public interface ITelegramIntegrationService
{
    /// <summary>
    /// Отправить уведомление о новом вопросе в Telegram
    /// </summary>
    /// <param name="notification">Данные уведомления</param>
    Task<Response<bool>> SendQuestionNotificationAsync(TelegramQuestionNotificationDto notification);
}