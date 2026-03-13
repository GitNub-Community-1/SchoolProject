// Services/Interfaces/IAIService.cs
using SchoolProject.Models.DTOs;
using WebAPIWithJWTAndIdentity.Response;

namespace SchoolProject.Services.Interfaces;

public interface IAIService
{
    // ===== ЧАТЫ =====
    Task<Response<ChatSessionDto>> CreateChatSessionAsync(int userId, string? initialMessage = null);
    Task<Response<List<ChatSessionDto>>> GetUserChatSessionsAsync(int userId);
    Task<Response<ChatSessionDto>> GetChatSessionAsync(int sessionId, int userId);
    Task<Response<bool>> DeleteChatSessionAsync(int sessionId, int userId);
    Task<Response<ChatSessionDto>> RenameChatSessionAsync(int sessionId, string newTitle, int userId);
    
    // ===== СООБЩЕНИЯ =====
    Task<Response<ChatMessageDto>> SendMessageAsync(int sessionId, string message, int userId);
    Task<Response<List<ChatMessageDto>>> GetChatMessagesAsync(int sessionId, int userId);
    
    // ===== RAG (для гостей/одноразок) =====
    Task<Response<ChatMessageDto>> AskQuestionAsync(string question, Guid? guestId = null);
    
    // ===== УПРАВЛЕНИЕ ДОКУМЕНТАМИ =====
    Task<Response<bool>> LoadDocumentAsync(string filePath);
    Task<Response<bool>> ReloadAllDocumentsAsync();
    Task<Response<DocumentInfoDto>> GetDocumentInfoAsync(string fileName);
    Task<Response<List<DocumentInfoDto>>> GetAllDocumentsInfoAsync();
}

