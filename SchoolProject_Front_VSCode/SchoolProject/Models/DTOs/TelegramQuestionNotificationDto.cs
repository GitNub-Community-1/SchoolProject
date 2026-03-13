namespace SchoolProject.Models.DTOs;

public class TelegramQuestionNotificationDto
{
    /// <summary>Имя отправителя (анонимно или имя пользователя)</summary>
    public string SenderName { get; set; } = string.Empty;
    
    /// <summary>Текст вопроса</summary>
    public string QuestionText { get; set; } = string.Empty;
    
    /// <summary>Категория вопроса (если есть)</summary>
    public string? Category { get; set; }
    
    /// <summary>ID вопроса (для ссылки)</summary>
    public int QuestionId { get; set; }
    
    /// <summary>Тип отправителя: "Ученик", "Родитель", "Гость"</summary>
    public string SenderType { get; set; } = string.Empty;
    
    /// <summary>Время отправки</summary>
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}