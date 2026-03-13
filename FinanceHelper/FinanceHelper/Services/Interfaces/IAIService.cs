using FinanceHelper.Components.Pages;
using FinanceHelper.Models.Dtos;
using WebAPIWithJWTAndIdentity.Response;

namespace Infrastructure.Services;

public interface IAiService
{
    
    Task<Response<string>> GetFinancialAdviceAsync(int userId, string adviceType);
    
    Task<Response<string>> AskAiQuestionAsync(string question, int userId);
    
    Task<Response<string>> GetBiWeeklyReportAsync(int userId);

    Task<Response<List<ChatSessionDto>>> GetChatHistoryAsync(int userId);
    
    Task<Response<List<ChatMessageDto>>> GetChatMessagesAsync(int sessionId);
    Task<Response<ChatSessionDto>> CreateChatSessionAsync(int userId, string title);
    Task<Response<bool>> UpdateChatTitleAsync(int sessionId, string newTitle);
}