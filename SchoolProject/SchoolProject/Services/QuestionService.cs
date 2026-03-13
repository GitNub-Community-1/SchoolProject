using System.Net;
using AutoMapper;
using FinanceHelper.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SchoolProject.Data;
using SchoolProject.Models.DTOs;
using SchoolProject.Services.Interfaces;

using WebAPIWithJWTAndIdentity.Response;

namespace SchoolProject.Services;

public class QuestionService : IQuestionService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly IMemoryCache _memoryCache;
    private const int DefaultCacheTimeMinutes = 5;
    private const int ItemCacheTimeMinutes = 2;

    public QuestionService(
        ApplicationDbContext context, 
        IMapper mapper, 
        IMemoryCache memoryCache)
    {
        _context = context;
        _mapper = mapper;
        _memoryCache = memoryCache;
    }

    #region Cache Keys

    private static string GetUserQuestionsCacheKey(int userId) => $"questions_user_{userId}";
    private static string GetGuestQuestionsCacheKey(Guid userGuid) => $"questions_guest_{userGuid}";
    private static string GetQuestionCacheKey(int id) => $"question_{id}";
    private const string AdminQuestionsCacheKey = "questions_admin";
    private static string GetAdminPagedCacheKey(int page, int pageSize) => $"questions_admin_paged_{page}_{pageSize}";

    #endregion

    #region Cache Invalidation

    private async Task InvalidateUserCachesAsync(int? userId = null, Guid? userGuid = null)
    {
        var tasks = new List<Task>();

        if (userId.HasValue)
        {
            _memoryCache.Remove(GetUserQuestionsCacheKey(userId.Value));
        }

        if (userGuid.HasValue)
        {
            _memoryCache.Remove(GetGuestQuestionsCacheKey(userGuid.Value));
        }

        // Инвалидируем админские кеши (все страницы)
        _memoryCache.Remove(AdminQuestionsCacheKey);
        // Можно добавить удаление по паттерну, но IMemoryCache не поддерживает
        // Поэтому для простоты будем хранить ключи страниц в отдельном списке или использовать IDistributedCache
        
        await Task.CompletedTask;
    }

    #endregion

    public async Task<Response<List<QuestionDto>>> GetQuestionsSignedUsersAsync(int userId)
    {
        var cacheKey = GetUserQuestionsCacheKey(userId);

        if (_memoryCache.TryGetValue(cacheKey, out Response<List<QuestionDto>>? cachedResponse))
            return cachedResponse!;

        var questions = await _context.Questions
            .Where(q => q.UserId == userId)
            .OrderByDescending(q => q.Id) // Предполагаем, что новые вопросы имеют больший Id
            .ToListAsync();

        var result = _mapper.Map<List<QuestionDto>>(questions);
        var response = new Response<List<QuestionDto>>(HttpStatusCode.OK, "Success", result);

        _memoryCache.Set(cacheKey, response, TimeSpan.FromMinutes(DefaultCacheTimeMinutes));
        return response;
    }

    public async Task<Response<PagedResult<QuestionDto>>> GetQuestionsSignedUsersPagedAsync(
        int userId, 
        int page = 1, 
        int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var cacheKey = $"questions_user_paged_{userId}_{page}_{pageSize}";

        if (_memoryCache.TryGetValue(cacheKey, out Response<PagedResult<QuestionDto>>? cachedResponse))
            return cachedResponse!;

        var query = _context.Questions
            .Where(q => q.UserId == userId)
            .OrderByDescending(q => q.Id);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var result = new PagedResult<QuestionDto>
        {
            Items = _mapper.Map<List<QuestionDto>>(items),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };

        var response = new Response<PagedResult<QuestionDto>>(HttpStatusCode.OK, "Success", result);
        
        _memoryCache.Set(cacheKey, response, TimeSpan.FromMinutes(DefaultCacheTimeMinutes));
        return response;
    }

    public async Task<Response<QuestionDto>> AddQuestionAsync(QuestionCreatDto dto, int userId)
    {
        // Валидация
        if (string.IsNullOrWhiteSpace(dto.Title))
            return new Response<QuestionDto>(HttpStatusCode.BadRequest, "Title is required");
        
        if (string.IsNullOrWhiteSpace(dto.QuestionText))
            return new Response<QuestionDto>(HttpStatusCode.BadRequest, "Question text is required");

        var question = _mapper.Map<Question>(dto);
        question.Id = 0;
        question.UserId = userId;
        
        _context.Questions.Add(question);
        await _context.SaveChangesAsync();

        var result = _mapper.Map<QuestionDto>(question);
        
        // Инвалидация кешей
        await InvalidateUserCachesAsync(userId: userId);
        _memoryCache.Remove(AdminQuestionsCacheKey);

        return new Response<QuestionDto>(HttpStatusCode.Created, "Question created successfully", result);
    }

    public async Task<Response<QuestionDto>> UpdateQuestionAsync(QuestionDto dto, int userId)
    {
        // Валидация
        if (string.IsNullOrWhiteSpace(dto.Title))
            return new Response<QuestionDto>(HttpStatusCode.BadRequest, "Title is required");
        
        if (string.IsNullOrWhiteSpace(dto.QuestionText))
            return new Response<QuestionDto>(HttpStatusCode.BadRequest, "Question text is required");

        var question = await _context.Questions.FindAsync(dto.Id);
        
        if (question == null)
            return new Response<QuestionDto>(HttpStatusCode.NotFound, "Question not found");
            
        if (question.UserId != userId)
            return new Response<QuestionDto>(HttpStatusCode.Forbidden, "Access denied");

        // Обновляем только разрешенные поля
        question.Title = dto.Title;
        question.QuestionText = dto.QuestionText;
        
        await _context.SaveChangesAsync();

        // Инвалидация кешей
        await InvalidateUserCachesAsync(userId: userId);
        _memoryCache.Remove(GetQuestionCacheKey(dto.Id));
        _memoryCache.Remove(AdminQuestionsCacheKey);

        return new Response<QuestionDto>(HttpStatusCode.OK, "Question updated successfully", _mapper.Map<QuestionDto>(question));
    }

    public async Task<Response<string>> DeleteQuestionAsync(int id, int userId)
    {
        var question = await _context.Questions.FindAsync(id);
        
        if (question == null)
            return new Response<string>(HttpStatusCode.NotFound, "Question not found");
            
        if (question.UserId != userId)
            return new Response<string>(HttpStatusCode.Forbidden, "Access denied");

        _context.Questions.Remove(question);
        await _context.SaveChangesAsync();

        // Инвалидация кешей
        await InvalidateUserCachesAsync(userId: userId);
        _memoryCache.Remove(GetQuestionCacheKey(id));
        _memoryCache.Remove(AdminQuestionsCacheKey);

        return new Response<string>(HttpStatusCode.OK, "Question deleted successfully");
    }

    public async Task<Response<QuestionDto>> GetQuestionByIdAsync(int id, int userId)
    {
        var cacheKey = GetQuestionCacheKey(id);

        if (_memoryCache.TryGetValue(cacheKey, out Response<QuestionDto>? cachedResponse))
            return cachedResponse!;

        var question = await _context.Questions.FindAsync(id);
        
        if (question == null)
            return new Response<QuestionDto>(HttpStatusCode.NotFound, "Question not found");
            
        if (question.UserId != userId)
            return new Response<QuestionDto>(HttpStatusCode.Forbidden, "Access denied");

        var result = _mapper.Map<QuestionDto>(question);
        var response = new Response<QuestionDto>(HttpStatusCode.OK, "Success", result);

        _memoryCache.Set(cacheKey, response, TimeSpan.FromMinutes(ItemCacheTimeMinutes));
        return response;
    }

    public async Task<Response<PagedResult<QuestionDto>>> GetAllQuestionsForAdminPagedAsync(
        int page = 1, 
        int pageSize = 20,
        bool? isAnswered = null,
        int? userId = null)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var cacheKey = $"admin_questions_paged_{page}_{pageSize}_{isAnswered}_{userId}";

        if (_memoryCache.TryGetValue(cacheKey, out Response<PagedResult<QuestionDto>>? cachedResponse))
            return cachedResponse!;

        var query = _context.Questions
            .OrderByDescending(q => q.Id)
            .AsQueryable();

        // Применяем фильтры
        if (isAnswered.HasValue)
            query = query.Where(q => q.IsAnswered == isAnswered.Value);

        if (userId.HasValue)
            query = query.Where(q => q.UserId == userId.Value);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var result = new PagedResult<QuestionDto>
        {
            Items = _mapper.Map<List<QuestionDto>>(items),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };

        var response = new Response<PagedResult<QuestionDto>>(HttpStatusCode.OK, "Success", result);
        
        _memoryCache.Set(cacheKey, response, TimeSpan.FromMinutes(DefaultCacheTimeMinutes));
        return response;
    }

    public async Task<Response<List<QuestionDto>>> GetAllQuestionGhostUsersAsync(Guid userGuid)
    {
        var cacheKey = GetGuestQuestionsCacheKey(userGuid);

        if (_memoryCache.TryGetValue(cacheKey, out Response<List<QuestionDto>>? cachedResponse))
            return cachedResponse!;

        var questions = await _context.Questions
            .Where(q => q.UserGuid == userGuid)
            .OrderByDescending(q => q.Id)
            .ToListAsync();

        var result = _mapper.Map<List<QuestionDto>>(questions);
        var response = new Response<List<QuestionDto>>(HttpStatusCode.OK, "Success", result);

        _memoryCache.Set(cacheKey, response, TimeSpan.FromMinutes(DefaultCacheTimeMinutes));
        return response;
    }

    public async Task<Response<PagedResult<QuestionDto>>> GetAllQuestionGhostUsersPagedAsync(
        Guid userGuid, 
        int page = 1, 
        int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var cacheKey = $"questions_guest_paged_{userGuid}_{page}_{pageSize}";

        if (_memoryCache.TryGetValue(cacheKey, out Response<PagedResult<QuestionDto>>? cachedResponse))
            return cachedResponse!;

        var query = _context.Questions
            .Where(q => q.UserGuid == userGuid)
            .OrderByDescending(q => q.Id);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var result = new PagedResult<QuestionDto>
        {
            Items = _mapper.Map<List<QuestionDto>>(items),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };

        var response = new Response<PagedResult<QuestionDto>>(HttpStatusCode.OK, "Success", result);
        
        _memoryCache.Set(cacheKey, response, TimeSpan.FromMinutes(DefaultCacheTimeMinutes));
        return response;
    }

    public async Task<Response<QuestionDto>> SetQuestionAnswerAsync(SetAnswerDto dto, int adminId)
    {
        // Валидация
        if (dto.QuestionId <= 0)
            return new Response<QuestionDto>(HttpStatusCode.BadRequest, "Invalid question ID");

        var question = await _context.Questions.FindAsync(dto.QuestionId);

        if (question == null)
            return new Response<QuestionDto>(HttpStatusCode.NotFound, "Question not found");

        // Обновляем ответ и флаг answered
        question.Answer = dto.AnswerText;
        question.IsAnswered = !string.IsNullOrWhiteSpace(dto.AnswerText);
        
        // Если хотим принудительно закрыть вопрос без текста ответа
        if (dto.MarkAsAnsweredWithoutText)
            question.IsAnswered = true;

        await _context.SaveChangesAsync();

        // Инвалидация кешей
        await InvalidateUserCachesAsync(userId: question.UserId, userGuid: question.UserGuid);
        _memoryCache.Remove(GetQuestionCacheKey(dto.QuestionId));
        _memoryCache.Remove(AdminQuestionsCacheKey);

        var result = _mapper.Map<QuestionDto>(question);
        return new Response<QuestionDto>(HttpStatusCode.OK, "Answer updated successfully", result);
    }
}


