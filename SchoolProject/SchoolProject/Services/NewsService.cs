// Services/NewsService.cs
using System.Net;
using System.Text.Json;
using AutoMapper;
using FinanceHelper.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using SchoolProject.Data;
using SchoolProject.Extensions;
using SchoolProject.Models.DTOs;
using SchoolProject.Models.Entities;
using SchoolProject.Services.Interfaces;

using SchoolProject.Settings;

using WebAPIWithJWTAndIdentity.Response;

namespace SchoolProject.Services;

public class NewsService : INewsService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly IMemoryCache _cache;
    private readonly ContentSettings _settings;
    private readonly ILogger<NewsService> _logger;

    public NewsService(
        ApplicationDbContext context,
        IMapper mapper,
        IMemoryCache cache,
        IOptions<ContentSettings> settings,
        ILogger<NewsService> logger)
    {
        _context = context;
        _mapper = mapper;
        _cache = cache;
        _settings = settings.Value;
        _logger = logger;
    }

    // ==================== НОВОСТИ ====================

    public async Task<Response<PagedResult<NewsDto>>> GetNewsAsync(int page = 1, int pageSize = 10)
    {
        var cacheKey = $"news_paged_{page}_{pageSize}";

        if (_cache.TryGetValue(cacheKey, out PagedResult<NewsDto>? cached))
            return new Response<PagedResult<NewsDto>>(HttpStatusCode.OK, "Success", cached!);

        var query = _context.News
            .Include(n => n.Author)
            .Include(n => n.Category)
            .Where(n => n.IsPublished)
            .OrderByDescending(n => n.IsPinned)
            .ThenByDescending(n => n.PublishedAt);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var result = new PagedResult<NewsDto>
        {
            Items = _mapper.Map<List<NewsDto>>(items),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };

        _cache.Set(cacheKey, result, TimeSpan.FromMinutes(5));

        return new Response<PagedResult<NewsDto>>(HttpStatusCode.OK, "Success", result);
    }

    public async Task<Response<NewsDto>> GetNewsByIdAsync(int id)
    {
        var cacheKey = $"news_{id}";

        if (_cache.TryGetValue(cacheKey, out NewsDto? cached))
            return new Response<NewsDto>(HttpStatusCode.OK, "Success", cached!);

        var news = await _context.News
            .Include(n => n.Author)
            .Include(n => n.Category)
            .FirstOrDefaultAsync(n => n.Id == id);

        if (news == null)
            return new Response<NewsDto>(HttpStatusCode.NotFound, "Новость не найдена");

        // Увеличиваем счётчик просмотров
        news.Views++;
        await _context.SaveChangesAsync();

        var result = _mapper.Map<NewsDto>(news);
        _cache.Set(cacheKey, result, TimeSpan.FromMinutes(5));

        return new Response<NewsDto>(HttpStatusCode.OK, "Success", result);
    }

    public async Task<Response<NewsDto>> CreateNewsAsync(CreateNewsDto dto, int authorId)
    {
        try
        {
            var news = new News
            {
                Title = dto.Title,
                Content = dto.Content,
                PreviewImage = dto.PreviewImage,
                Images = dto.Images != null ? JsonSerializer.Serialize(dto.Images) : null,
                CategoryId = dto.CategoryId,
                AuthorId = authorId,
                IsPublished = dto.IsPublished,
                PublishedAt = dto.IsPublished ? DateTime.UtcNow : null,
                Tags = dto.Tags != null ? JsonSerializer.Serialize(dto.Tags) : null,
                CreatedAt = DateTime.UtcNow
            };

            _context.News.Add(news);
            await _context.SaveChangesAsync();

            // Очищаем кеш
            ClearNewsCache();

            var result = _mapper.Map<NewsDto>(news);
            return new Response<NewsDto>(HttpStatusCode.Created, "Новость создана", result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка создания новости");
            return new Response<NewsDto>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    public async Task<Response<NewsDto>> UpdateNewsAsync(int id, UpdateNewsDto dto, int authorId)
    {
        try
        {
            var news = await _context.News.FindAsync(id);
            if (news == null)
                return new Response<NewsDto>(HttpStatusCode.NotFound, "Новость не найдена");

            // Проверка прав (автор или админ)
            if (news.AuthorId != authorId && !await IsAdminAsync(authorId))
                return new Response<NewsDto>(HttpStatusCode.Forbidden, "Нет прав на редактирование");

            news.Title = dto.Title;
            news.Content = dto.Content;
            news.PreviewImage = dto.PreviewImage;
            news.Images = dto.Images != null ? JsonSerializer.Serialize(dto.Images) : null;
            news.CategoryId = dto.CategoryId;
            news.Tags = dto.Tags != null ? JsonSerializer.Serialize(dto.Tags) : null;
            news.UpdatedAt = DateTime.UtcNow;

            // Если публикуем впервые
            if (!news.IsPublished && dto.IsPublished)
            {
                news.PublishedAt = DateTime.UtcNow;
            }
            news.IsPublished = dto.IsPublished;

            await _context.SaveChangesAsync();

            // Очищаем кеш
            ClearNewsCache(id);

            var result = _mapper.Map<NewsDto>(news);
            return new Response<NewsDto>(HttpStatusCode.OK, "Новость обновлена", result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка обновления новости");
            return new Response<NewsDto>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    public async Task<Response<bool>> DeleteNewsAsync(int id, int authorId)
    {
        try
        {
            var news = await _context.News.FindAsync(id);
            if (news == null)
                return new Response<bool>(HttpStatusCode.NotFound, "Новость не найдена");

            // Проверка прав
            if (news.AuthorId != authorId && !await IsAdminAsync(authorId))
                return new Response<bool>(HttpStatusCode.Forbidden, "Нет прав на удаление");

            _context.News.Remove(news);
            await _context.SaveChangesAsync();

            // Очищаем кеш
            ClearNewsCache(id);

            return new Response<bool>(HttpStatusCode.OK, "Новость удалена", true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка удаления новости");
            return new Response<bool>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    public async Task<Response<bool>> PinNewsAsync(int id, bool isPinned)
    {
        try
        {
            var news = await _context.News.FindAsync(id);
            if (news == null)
                return new Response<bool>(HttpStatusCode.NotFound, "Новость не найдена");

            news.IsPinned = isPinned;
            await _context.SaveChangesAsync();

            ClearNewsCache();

            return new Response<bool>(HttpStatusCode.OK, isPinned ? "Новость закреплена" : "Новость откреплена", true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка закрепления новости");
            return new Response<bool>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    // ==================== ОБЪЯВЛЕНИЯ ====================

    public async Task<Response<PagedResult<AnnouncementDto>>> GetAnnouncementsAsync(int page = 1, int pageSize = 10, bool onlyActive = true)
    {
        var cacheKey = $"announcements_paged_{page}_{pageSize}_{onlyActive}";

        if (_cache.TryGetValue(cacheKey, out PagedResult<AnnouncementDto>? cached))
            return new Response<PagedResult<AnnouncementDto>>(HttpStatusCode.OK, "Success", cached!);

        var now = DateTime.UtcNow;
        var query = _context.Announcements
            .Include(a => a.Author)
            .AsQueryable();

        if (onlyActive)
        {
            query = query.Where(a => a.IsActive && 
                                     a.ValidFrom <= now && 
                                     (!a.ValidTo.HasValue || a.ValidTo.Value >= now));
        }

        query = query.OrderByDescending(a => a.IsUrgent)
                    .ThenByDescending(a => a.CreatedAt);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var result = new PagedResult<AnnouncementDto>
        {
            Items = _mapper.Map<List<AnnouncementDto>>(items),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };

        _cache.Set(cacheKey, result, TimeSpan.FromMinutes(5));

        return new Response<PagedResult<AnnouncementDto>>(HttpStatusCode.OK, "Success", result);
    }

    public async Task<Response<AnnouncementDto>> GetAnnouncementByIdAsync(int id)
    {
        var announcement = await _context.Announcements
            .Include(a => a.Author)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (announcement == null)
            return new Response<AnnouncementDto>(HttpStatusCode.NotFound, "Объявление не найдено");

        var result = _mapper.Map<AnnouncementDto>(announcement);
        return new Response<AnnouncementDto>(HttpStatusCode.OK, "Success", result);
    }

    public async Task<Response<AnnouncementDto>> CreateAnnouncementAsync(CreateAnnouncementDto dto, int authorId)
    {
        try
        {
            var announcement = new Announcement
            {
                Title = dto.Title,
                Content = dto.Content,
                AuthorId = authorId,
                IsUrgent = dto.IsUrgent,
                IsActive = true,
                ValidFrom = dto.ValidFrom.ToUniversalTime(),
                ValidTo = dto.ValidTo?.ToUniversalTime(),
                TargetGroups = dto.TargetGroups != null ? JsonSerializer.Serialize(dto.TargetGroups) : null,
                CreatedAt = DateTime.UtcNow
            };

            _context.Announcements.Add(announcement);
            await _context.SaveChangesAsync();

            // Очищаем кеш
            ClearAnnouncementsCache();

            var result = _mapper.Map<AnnouncementDto>(announcement);
            return new Response<AnnouncementDto>(HttpStatusCode.Created, "Объявление создано", result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка создания объявления");
            return new Response<AnnouncementDto>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    public async Task<Response<AnnouncementDto>> UpdateAnnouncementAsync(int id, UpdateAnnouncementDto dto, int authorId)
    {
        try
        {
            var announcement = await _context.Announcements.FindAsync(id);
            if (announcement == null)
                return new Response<AnnouncementDto>(HttpStatusCode.NotFound, "Объявление не найдено");

            if (announcement.AuthorId != authorId && !await IsAdminAsync(authorId))
                return new Response<AnnouncementDto>(HttpStatusCode.Forbidden, "Нет прав на редактирование");

            announcement.Title = dto.Title;
            announcement.Content = dto.Content;
            announcement.IsUrgent = dto.IsUrgent;
            announcement.IsActive = dto.IsActive;
            announcement.ValidFrom = dto.ValidFrom.ToUniversalTime();
            announcement.ValidTo = dto.ValidTo?.ToUniversalTime();
            announcement.TargetGroups = dto.TargetGroups != null ? JsonSerializer.Serialize(dto.TargetGroups) : null;
            announcement.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            ClearAnnouncementsCache();

            var result = _mapper.Map<AnnouncementDto>(announcement);
            return new Response<AnnouncementDto>(HttpStatusCode.OK, "Объявление обновлено", result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка обновления объявления");
            return new Response<AnnouncementDto>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    public async Task<Response<bool>> DeleteAnnouncementAsync(int id, int authorId)
    {
        try
        {
            var announcement = await _context.Announcements.FindAsync(id);
            if (announcement == null)
                return new Response<bool>(HttpStatusCode.NotFound, "Объявление не найдено");

            if (announcement.AuthorId != authorId && !await IsAdminAsync(authorId))
                return new Response<bool>(HttpStatusCode.Forbidden, "Нет прав на удаление");

            _context.Announcements.Remove(announcement);
            await _context.SaveChangesAsync();

            ClearAnnouncementsCache();

            return new Response<bool>(HttpStatusCode.OK, "Объявление удалено", true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка удаления объявления");
            return new Response<bool>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    public async Task<Response<bool>> MarkAsUrgentAsync(int id, bool isUrgent)
    {
        try
        {
            var announcement = await _context.Announcements.FindAsync(id);
            if (announcement == null)
                return new Response<bool>(HttpStatusCode.NotFound, "Объявление не найдено");

            announcement.IsUrgent = isUrgent;
            await _context.SaveChangesAsync();

            ClearAnnouncementsCache();

            return new Response<bool>(HttpStatusCode.OK, isUrgent ? "Объявление помечено как срочное" : "Срочность снята", true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка изменения срочности");
            return new Response<bool>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    // ==================== КАТЕГОРИИ ====================

    public async Task<Response<List<NewsCategoryDto>>> GetCategoriesAsync()
    {
        var cacheKey = "news_categories";

        if (_cache.TryGetValue(cacheKey, out List<NewsCategoryDto>? cached))
            return new Response<List<NewsCategoryDto>>(HttpStatusCode.OK, "Success", cached!);

        var categories = await _context.NewsCategories
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync();

        var result = _mapper.Map<List<NewsCategoryDto>>(categories);
        _cache.Set(cacheKey, result, TimeSpan.FromHours(1));

        return new Response<List<NewsCategoryDto>>(HttpStatusCode.OK, "Success", result);
    }

    // ==================== ПРИВАТНЫЕ МЕТОДЫ ====================

    private async Task<bool> IsAdminAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId);
    
        // Проверяем разные возможные названия полей с ролью
        if (user == null) return false;
    
        // Вариант 1: если есть свойство Role
        var roleProperty = user.GetType().GetProperty("Role");
        if (roleProperty != null)
        {
            var role = roleProperty.GetValue(user)?.ToString();
            return role == "Admin";
        }
    
        // Вариант 2: если есть свойство UserRole
        var userRoleProperty = user.GetType().GetProperty("UserRole");
        if (userRoleProperty != null)
        {
            var role = userRoleProperty.GetValue(user)?.ToString();
            return role == "Admin";
        }
    
        // Вариант 3: если есть свойство RoleId
        var roleIdProperty = user.GetType().GetProperty("RoleId");
        if (roleIdProperty != null)
        {
            var roleId = roleIdProperty.GetValue(user)?.ToString();
            return roleId == "1"; // предположим 1 = Admin
        }
    
        return false;
    }

    private void ClearNewsCache(int? specificId = null)
    {
        // Очищаем кеш списков
        _cache.RemoveByPrefix("news_paged_");
        
        // Очищаем конкретную новость
        if (specificId.HasValue)
        {
            _cache.Remove($"news_{specificId}");
        }
    }

    private void ClearAnnouncementsCache()
    {
        _cache.RemoveByPrefix("announcements_paged_");
    }
}


