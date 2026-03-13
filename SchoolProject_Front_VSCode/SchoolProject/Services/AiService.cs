// Services/AIService.cs

using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SchoolProject.Data;
using SchoolProject.Models.DTOs;
using SchoolProject.Models.Entities;
using SchoolProject.Services.Interfaces;

using Test_RAG_System.Models.Entities;
using WebAPIWithJWTAndIdentity.Response;
using Test_RAG_System.Services; // Твои RAG сервисы

namespace SchoolProject.Services;

public class AIService : IAIService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly IMemoryCache _cache;
    private readonly IConfiguration _configuration;
    
    // RAG сервисы из твоего кода
    private readonly EmbeddingService _embeddingService;
    private readonly GroqAPIService _groqService;
    private readonly ChunkService _chunkService;
    private readonly PromtAndDocumentService _promptService;
    
    private const int MaxChunkSize = 500;
    private const int ChunkOverlap = 100;
    private const float RelevanceThreshold = 0.5f;
    private const int TopKChunks = 5;

    public AIService(
        ApplicationDbContext context,
        IMapper mapper,
        IMemoryCache cache,
        IConfiguration configuration)
    {
        _context = context;
        _mapper = mapper;
        _cache = cache;
        _configuration = configuration;
        
        // Инициализация RAG сервисов с ключами из конфигурации
        var groqApiKey = _configuration["Groq:ApiKey"] ?? throw new Exception("Groq API key not configured");
        var hfApiKey = _configuration["HuggingFace:ApiKey"] ?? throw new Exception("HuggingFace API key not configured");
        var hfModel = _configuration["HuggingFace:EmbeddingModel"] ?? "BAAI/bge-base-en-v1.5";
        
        _embeddingService = new EmbeddingService(hfApiKey, hfModel);
        _groqService = new GroqAPIService(groqApiKey);
        _chunkService = new ChunkService(_embeddingService);
        _promptService = new PromtAndDocumentService();
    }

    // ==================== ЧАТЫ ====================

    public async Task<Response<ChatSessionDto>> CreateChatSessionAsync(int userId, string? initialMessage = null)
    {
        var session = new ChatSession
        {
            UserId = userId,
            Title = "Новый чат",
            CreatedAt = DateTime.UtcNow
        };

        _context.ChatSessions.Add(session);
        await _context.SaveChangesAsync();

        // Если есть начальное сообщение - отправляем его
        if (!string.IsNullOrWhiteSpace(initialMessage))
        {
            await SendMessageAsync(session.Id, initialMessage, userId);
            
            // Автоматически генерируем название чата на основе первого сообщения
            await GenerateChatTitleAsync(session.Id, initialMessage, userId);
        }

        var result = _mapper.Map<ChatSessionDto>(session);
        return new Response<ChatSessionDto>(HttpStatusCode.Created, "Чат создан", result);
    }

    public async Task<Response<List<ChatSessionDto>>> GetUserChatSessionsAsync(int userId)
    {
        var cacheKey = $"chat_sessions_user_{userId}";
        
        if (_cache.TryGetValue(cacheKey, out Response<List<ChatSessionDto>>? cached))
            return cached!;

        var sessions = await _context.ChatSessions
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();

        var result = _mapper.Map<List<ChatSessionDto>>(sessions);
        var response = new Response<List<ChatSessionDto>>(HttpStatusCode.OK, "Success", result);
        
        _cache.Set(cacheKey, response, TimeSpan.FromMinutes(5));
        return response;
    }

    public async Task<Response<ChatSessionDto>> GetChatSessionAsync(int sessionId, int userId)
    {
        var session = await _context.ChatSessions
            .FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == userId);

        if (session == null)
            return new Response<ChatSessionDto>(HttpStatusCode.NotFound, "Чат не найден");

        var result = _mapper.Map<ChatSessionDto>(session);
        return new Response<ChatSessionDto>(HttpStatusCode.OK, "Success", result);
    }

    public async Task<Response<bool>> DeleteChatSessionAsync(int sessionId, int userId)
    {
        var session = await _context.ChatSessions
            .Include(s => s.ChatMessages)
            .FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == userId);

        if (session == null)
            return new Response<bool>(HttpStatusCode.NotFound, "Чат не найден");

        _context.ChatMessages.RemoveRange(session.ChatMessages);
        _context.ChatSessions.Remove(session);
        await _context.SaveChangesAsync();

        // Чистим кеш
        _cache.Remove($"chat_sessions_user_{userId}");
        _cache.Remove($"chat_messages_{sessionId}");

        return new Response<bool>(HttpStatusCode.OK, "Чат удалён", true);
    }

    public async Task<Response<ChatSessionDto>> RenameChatSessionAsync(int sessionId, string newTitle, int userId)
    {
        var session = await _context.ChatSessions
            .FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == userId);

        if (session == null)
            return new Response<ChatSessionDto>(HttpStatusCode.NotFound, "Чат не найден");

        session.Title = newTitle;
        await _context.SaveChangesAsync();

        _cache.Remove($"chat_sessions_user_{userId}");

        var result = _mapper.Map<ChatSessionDto>(session);
        return new Response<ChatSessionDto>(HttpStatusCode.OK, "Чат переименован", result);
    }

    // ==================== СООБЩЕНИЯ ====================

    public async Task<Response<ChatMessageDto>> SendMessageAsync(int sessionId, string message, int userId)
    {
        // Проверяем доступ к чату
        var session = await _context.ChatSessions
            .FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == userId);

        if (session == null)
            return new Response<ChatMessageDto>(HttpStatusCode.NotFound, "Чат не найден");

        // Сохраняем сообщение пользователя
        var userMessage = new ChatMessage
        {
            ChatSessionId = sessionId,
            Role = "user",
            Content = message,
            Timestamp = DateTime.UtcNow
        };

        _context.ChatMessages.Add(userMessage);
        await _context.SaveChangesAsync();

        // Получаем контекст из документов школы (RAG)
        var relevantChunks = await GetRelevantChunksAsync(message);
        
        string context = string.Empty;
        if (relevantChunks.Any())
        {
            context = string.Join("\n\n", relevantChunks.Select(c => c.Text));
        }

        // Формируем промпт с контекстом
        var systemPrompt = @"Ты - AI ассистент школьного проекта. Отвечай на вопросы, используя предоставленный контекст о школе.
Если в контексте нет информации - используй свои знания, но укажи, что это общая информация, не из школьных документов.
Отвечай дружелюбно и полезно.";

        var userPrompt = context.Any() 
            ? $"КОНТЕКСТ О ШКОЛЕ:\n{context}\n\nВОПРОС: {message}"
            : $"ВОПРОС: {message} (информации из школьных документов нет)";

        // Получаем ответ от AI
        var answer = await _groqService.CallGroqAsync(systemPrompt, userPrompt);

        // Сохраняем ответ ассистента
        var assistantMessage = new ChatMessage
        {
            ChatSessionId = sessionId,
            Role = "assistant",
            Content = answer,
            ThinkingProcess = relevantChunks.Any() 
                ? $"Использовано {relevantChunks.Count} чанков из документов" 
                : "Ответ без использования школьных документов",
            Timestamp = DateTime.UtcNow
        };

        _context.ChatMessages.Add(assistantMessage);
        await _context.SaveChangesAsync();

        // Если это второе сообщение в чате (после приветствия) - генерируем название
        var messageCount = await _context.ChatMessages
            .CountAsync(m => m.ChatSessionId == sessionId);

        if (messageCount == 2) // user + assistant
        {
            await GenerateChatTitleAsync(sessionId, message, userId);
        }

        // Чистим кеш сообщений
        _cache.Remove($"chat_messages_{sessionId}");

        var result = _mapper.Map<ChatMessageDto>(assistantMessage);
        return new Response<ChatMessageDto>(HttpStatusCode.OK, "Ответ получен", result);
    }

    public async Task<Response<List<ChatMessageDto>>> GetChatMessagesAsync(int sessionId, int userId)
    {
        var cacheKey = $"chat_messages_{sessionId}";

        if (_cache.TryGetValue(cacheKey, out Response<List<ChatMessageDto>>? cached))
            return cached!;

        var session = await _context.ChatSessions
            .FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == userId);

        if (session == null)
            return new Response<List<ChatMessageDto>>(HttpStatusCode.NotFound, "Чат не найден");

        var messages = await _context.ChatMessages
            .Where(m => m.ChatSessionId == sessionId)
            .OrderBy(m => m.Timestamp)
            .ToListAsync();

        var result = _mapper.Map<List<ChatMessageDto>>(messages);
        var response = new Response<List<ChatMessageDto>>(HttpStatusCode.OK, "Success", result);
        
        _cache.Set(cacheKey, response, TimeSpan.FromMinutes(5));
        return response;
    }

    // ==================== RAG ДЛЯ ГОСТЕЙ ====================

    public async Task<Response<ChatMessageDto>> AskQuestionAsync(string question, Guid? guestId = null)
    {
        if (string.IsNullOrWhiteSpace(question))
            return new Response<ChatMessageDto>(HttpStatusCode.BadRequest, "Вопрос не может быть пустым");

        // Получаем релевантные чанки
        var relevantChunks = await GetRelevantChunksAsync(question);

        string context = string.Empty;
        string thinkingProcess = string.Empty;

        if (relevantChunks.Any())
        {
            context = string.Join("\n\n", relevantChunks.Select(c => c.Text));
            thinkingProcess = $"Найдено {relevantChunks.Count} релевантных фрагментов\n" +
                             $"Топ скоринг: {relevantChunks.First().Score:F3}";
        }
        else
        {
            thinkingProcess = "Информация в документах не найдена, используется общая база знаний";
        }

        // Формируем промпт
        var systemPrompt = @"Ты - AI ассистент школьного проекта. Отвечай на вопросы, используя предоставленный контекст о школе.
Если контекст пуст или нерелевантен - используй свои знания, но укажи, что точной информации из школьных документов нет.
Отвечай кратко, но информативно.";

        var userPrompt = relevantChunks.Any()
            ? $"КОНТЕКСТ ИЗ ДОКУМЕНТОВ ШКОЛЫ:\n{context}\n\nВОПРОС ПОЛЬЗОВАТЕЛЯ: {question}"
            : $"ВОПРОС ПОЛЬЗОВАТЕЛЯ: {question}\n\nПримечание: В школьных документах нет информации по этому вопросу.";

        // Получаем ответ
        var answer = await _groqService.CallGroqAsync(systemPrompt, userPrompt);

        // Создаем DTO с ответом
        var messageDto = new ChatMessageDto
        {
            Role = "assistant",
            Content = answer,
            Timestamp = DateTime.UtcNow
        };

        // Если есть guestId - сохраняем в историю (опционально)
        if (guestId.HasValue)
        {
            await SaveGuestMessageAsync(guestId.Value, question, answer, thinkingProcess);
        }

        return new Response<ChatMessageDto>(HttpStatusCode.OK, "Ответ получен", messageDto);
    }

    // ==================== УПРАВЛЕНИЕ ДОКУМЕНТАМИ ====================

    public async Task<Response<bool>> LoadDocumentAsync(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
                return new Response<bool>(HttpStatusCode.NotFound, "Файл не найден");

            var fileName = Path.GetFileName(filePath);
            var fileContent = await File.ReadAllTextAsync(filePath, Encoding.UTF8);
            var fileHash = ComputeFileHash(fileContent);

            // Проверяем, менялся ли файл
            var existingDoc = await _context.DocumentInfos
                .FirstOrDefaultAsync(d => d.FileName == fileName);

            if (existingDoc != null && existingDoc.FileHash == fileHash)
            {
                return new Response<bool>(HttpStatusCode.OK, "Файл не изменился, обновление не требуется", true);
            }

            // Очищаем документ через Groq
            var cleanPrompt = _promptService.GetCleaningPrompt();
            var cleanedDoc = await _groqService.CallGroqAsync(cleanPrompt, fileContent);

            // Чанкинг
            var chunks = _chunkService.ChunkDocument(cleanedDoc, MaxChunkSize, ChunkOverlap);

            // Удаляем старые чанки для этого файла
            var oldChunks = await _context.DocumentChunks
                .Where(c => c.DocumentName == fileName)
                .ToListAsync();
            
            _context.DocumentChunks.RemoveRange(oldChunks);

            // Создаем новые чанки с эмбеддингами
            var newChunks = new List<DocumentChunk>();
            foreach (var chunk in chunks)
            {
                var embedding = await _embeddingService.GetHuggingFaceEmbeddingAsync(chunk);
                newChunks.Add(new DocumentChunk
                {
                    DocumentName = fileName,
                    Content = chunk,
                    Embedding = embedding,
                    SourcePath = filePath,
                    LastUpdated = DateTime.UtcNow,
                    FileHash = fileHash
                });
            }

            await _context.DocumentChunks.AddRangeAsync(newChunks);

            // Обновляем информацию о документе
            if (existingDoc == null)
            {
                existingDoc = new DocumentInfo
                {
                    FileName = fileName,
                    FilePath = filePath,
                    FileHash = fileHash,
                    LastProcessed = DateTime.UtcNow,
                    ChunksCount = newChunks.Count
                };
                _context.DocumentInfos.Add(existingDoc);
            }
            else
            {
                existingDoc.FileHash = fileHash;
                existingDoc.LastProcessed = DateTime.UtcNow;
                existingDoc.ChunksCount = newChunks.Count;
            }

            await _context.SaveChangesAsync();

            // Чистим кеш
            _cache.Remove("all_documents_info");

            return new Response<bool>(HttpStatusCode.OK, $"Документ загружен: {newChunks.Count} чанков", true);
        }
        catch (Exception ex)
        {
            return new Response<bool>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    public async Task<Response<bool>> ReloadAllDocumentsAsync()
    {
        try
        {
            var documents = await _context.DocumentInfos.ToListAsync();
            
            foreach (var doc in documents)
            {
                if (File.Exists(doc.FilePath))
                {
                    await LoadDocumentAsync(doc.FilePath);
                }
            }

            return new Response<bool>(HttpStatusCode.OK, "Все документы перезагружены", true);
        }
        catch (Exception ex)
        {
            return new Response<bool>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    public async Task<Response<DocumentInfoDto>> GetDocumentInfoAsync(string fileName)
    {
        var doc = await _context.DocumentInfos
            .FirstOrDefaultAsync(d => d.FileName == fileName);

        if (doc == null)
            return new Response<DocumentInfoDto>(HttpStatusCode.NotFound, "Документ не найден");

        var result = new DocumentInfoDto
        {
            FileName = doc.FileName,
            ChunksCount = doc.ChunksCount,
            LastProcessed = doc.LastProcessed,
            Status = "Загружен"
        };

        return new Response<DocumentInfoDto>(HttpStatusCode.OK, "Success", result);
    }

    public async Task<Response<List<DocumentInfoDto>>> GetAllDocumentsInfoAsync()
    {
        var cacheKey = "all_documents_info";

        if (_cache.TryGetValue(cacheKey, out Response<List<DocumentInfoDto>>? cached))
            return cached!;

        var docs = await _context.DocumentInfos.ToListAsync();
        
        var result = docs.Select(d => new DocumentInfoDto
        {
            FileName = d.FileName,
            ChunksCount = d.ChunksCount,
            LastProcessed = d.LastProcessed,
            Status = "Загружен"
        }).ToList();

        var response = new Response<List<DocumentInfoDto>>(HttpStatusCode.OK, "Success", result);
        _cache.Set(cacheKey, response, TimeSpan.FromMinutes(10));

        return response;
    }

    // ==================== ПРИВАТНЫЕ МЕТОДЫ ====================

    private async Task<List<ScoredChunk>> GetRelevantChunksAsync(string question)
    {
        try
        {
            // Получаем все чанки из БД
            var chunks = await _context.DocumentChunks.ToListAsync();
            
            if (!chunks.Any())
                return new List<ScoredChunk>();

            // Конвертируем в формат для ChunkService
            var chunkEmbeddings = chunks.Select(c => new ChunkEmbedding
            {
                Text = c.Content,
                Vector = c.Embedding
            }).ToList();

            // Ищем релевантные
            var relevant = await _chunkService.FindRelevantChunksAsync(
                question, 
                chunkEmbeddings, 
                TopKChunks, 
                RelevanceThreshold);

            return relevant;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка поиска чанков: {ex.Message}");
            return new List<ScoredChunk>();
        }
    }

    private async Task GenerateChatTitleAsync(int sessionId, string firstMessage, int userId)
    {
        try
        {
            var prompt = $"Сгенерируй короткое название для чата (максимум 5 слов) на основе этого сообщения: \"{firstMessage}\". Только название, без кавычек и пояснений.";
            
            var title = await _groqService.CallGroqAsync(
                "Ты - AI, который генерирует короткие названия для чатов", 
                prompt);

            // Очищаем название от лишнего
            title = title.Trim().Trim('"', '\'', '.', '!', '?');
            
            if (title.Length > 50)
                title = title[..50];

            var session = await _context.ChatSessions.FindAsync(sessionId);
            if (session != null && session.UserId == userId)
            {
                session.Title = title;
                await _context.SaveChangesAsync();
                _cache.Remove($"chat_sessions_user_{userId}");
            }
        }
        catch
        {
            // Если не удалось сгенерировать - оставляем "Новый чат"
        }
    }

    private async Task SaveGuestMessageAsync(Guid guestId, string question, string answer, string thinking)
    {
        try
        {
            // Создаем временную сессию для гостя (можно сохранять в отдельную таблицу)
            var guestSession = new
            {
                Id = guestId,
                Question = question,
                Answer = answer,
                Thinking = thinking,
                Timestamp = DateTime.UtcNow
            };

            // TODO: Сохранять в отдельную таблицу для гостей
            // Пока просто логируем
            Console.WriteLine($"Гость {guestId}: {question} -> {answer}");
        }
        catch
        {
            // Игнорируем ошибки сохранения для гостей
        }
    }

    private string ComputeFileHash(string content)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(content);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}