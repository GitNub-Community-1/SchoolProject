using FinanceHelper.Models.Entities;
using SchoolProject.Models.DTOs;
using WebAPIWithJWTAndIdentity.Response;

namespace SchoolProject.Services.Interfaces;

public interface IQuestionService
{
    // ===== Базовые методы (с кешированием) =====
    
    /// <summary>
    /// Получить все вопросы конкретного пользователя (с кешированием)
    /// </summary>
    Task<Response<List<QuestionDto>>> GetQuestionsSignedUsersAsync(int userId);
    
    /// <summary>
    /// Получить все вопросы гостя (с кешированием)
    /// </summary>
    Task<Response<List<QuestionDto>>> GetAllQuestionGhostUsersAsync(Guid userGuid);
    
    /// <summary>
    /// Получить вопрос по ID с проверкой прав (с кешированием)
    /// </summary>
    Task<Response<QuestionDto>> GetQuestionByIdAsync(int id, int userId);
    
    /// <summary>
    /// Добавить новый вопрос
    /// </summary>
    Task<Response<QuestionDto>> AddQuestionAsync(QuestionCreatDto questionCreateDto, int userId);
    
    /// <summary>
    /// Обновить вопрос (только заголовок и текст)
    /// </summary>
    Task<Response<QuestionDto>> UpdateQuestionAsync(QuestionDto questionDto, int userId);
    
    /// <summary>
    /// Удалить вопрос
    /// </summary>
    Task<Response<string>> DeleteQuestionAsync(int id, int userId);
    

    // ===== НОВЫЕ пагинированные методы =====
    
    /// <summary>
    /// Получить вопросы пользователя с пагинацией
    /// </summary>
    Task<Response<PagedResult<QuestionDto>>> GetQuestionsSignedUsersPagedAsync(
        int userId, 
        int page = 1, 
        int pageSize = 20);
    
    /// <summary>
    /// Получить вопросы гостя с пагинацией
    /// </summary>
    Task<Response<PagedResult<QuestionDto>>> GetAllQuestionGhostUsersPagedAsync(
        Guid userGuid, 
        int page = 1, 
        int pageSize = 20);
    
    /// <summary>
    /// Получить все вопросы для админа с пагинацией и фильтрацией
    /// </summary>
    Task<Response<PagedResult<QuestionDto>>> GetAllQuestionsForAdminPagedAsync(
        int page = 1, 
        int pageSize = 20,
        bool? isAnswered = null,
        int? userId = null);
    

    // ===== ОБЪЕДИНЕННЫЙ метод для работы с ответами =====
    
    /// <summary>
    /// Установить ответ на вопрос (объединяет AnswerQuestionAsync и AnswerFlagChangeAsync)
    /// </summary>
    Task<Response<QuestionDto>> SetQuestionAnswerAsync(SetAnswerDto dto, int adminId);
    

    // ===== МЕТОДЫ, которые больше НЕ ИСПОЛЬЗУЮТСЯ (оставлены для совместимости) =====
    // Рекомендуется удалить после рефакторинга контроллеров
    
    /*
    [Obsolete("Используйте SetQuestionAnswerAsync вместо этого метода")]
    Task<Response<QuestionDto>> AnswerQuestionAsync(QuestionAnswerDto dto, int adminId);
    
    [Obsolete("Используйте SetQuestionAnswerAsync вместо этого метода")]
    Task<Response<QuestionDto>> AnswerFlagChangeAsync(int id, bool flag);
    
    [Obsolete("Используйте пагинированную версию GetAllQuestionsForAdminPagedAsync")]
    Task<Response<List<QuestionDto>>> GetAllQuestionForAdminAsync();
    */
}
