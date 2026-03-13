

// Services/EventService.cs
using System.Net;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using SchoolProject.Models.DTOs;
using SchoolProject.Models.Entities;
using SchoolProject.Services.Interfaces;
using SchoolProject.Settings;

using WebAPIWithJWTAndIdentity.Response;
using System.Text.Json;
using FinanceHelper.Models.Entities;
using SchoolProject.Data;
using SchoolProject.Models.Filters;

namespace SchoolProject.Services;

public class EventService : IEventService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly IMemoryCache _cache;
    private readonly EventSettings _settings;
    private readonly ILogger<EventService> _logger;

    public EventService(
        ApplicationDbContext context,
        IMapper mapper,
        IMemoryCache cache,
        IOptions<ContentSettings> settings,
        ILogger<EventService> logger)
    {
        _context = context;
        _mapper = mapper;
        _cache = cache;
        _settings = settings.Value.Events;
        _logger = logger;
    }

    public async Task<Response<PagedResult<EventDto>>> GetEventsAsync(EventFilterDto filter, int page = 1, int pageSize = 20)
    {
        var cacheKey = $"events_{JsonSerializer.Serialize(filter)}_{page}_{pageSize}";

        if (_cache.TryGetValue(cacheKey, out PagedResult<EventDto>? cached))
            return new Response<PagedResult<EventDto>>(HttpStatusCode.OK, "Success", cached!);

        var query = _context.Events
            .Include(e => e.EventType)
            .Include(e => e.Creator)
            .Where(e => e.IsPublished)
            .AsQueryable();

        // Применяем фильтры
        if (filter.EventTypeId.HasValue)
            query = query.Where(e => e.EventTypeId == filter.EventTypeId);

        if (filter.FromDate.HasValue)
            query = query.Where(e => e.EndDate >= filter.FromDate.Value);

        if (filter.ToDate.HasValue)
            query = query.Where(e => e.StartDate <= filter.ToDate.Value);

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var search = filter.SearchTerm.ToLower();
            query = query.Where(e => e.Title.ToLower().Contains(search) || 
                                     e.Description.ToLower().Contains(search));
        }

        if (filter.TargetGroups != null && filter.TargetGroups.Any())
        {
            // Фильтр по целевым группам (хранятся как JSON)
            query = query.Where(e => e.TargetGroups != null && 
                                     filter.TargetGroups.Any(tg => e.TargetGroups.Contains(tg)));
        }

        if (filter.OnlyUpcoming == true)
            query = query.Where(e => e.StartDate >= DateTime.UtcNow);

        if (filter.OnlyFree == true)
            query = query.Where(e => e.Price == null || e.Price == 0);

        if (!string.IsNullOrWhiteSpace(filter.Status))
            query = query.Where(e => e.Status == filter.Status);

        // Сортировка
        query = query.OrderBy(e => e.StartDate);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var result = new PagedResult<EventDto>
        {
            Items = _mapper.Map<List<EventDto>>(items),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };

        _cache.Set(cacheKey, result, TimeSpan.FromMinutes(5));

        return new Response<PagedResult<EventDto>>(HttpStatusCode.OK, "Success", result);
    }

    public async Task<Response<EventDto>> GetEventByIdAsync(int id)
    {
        var cacheKey = $"event_{id}";

        if (_cache.TryGetValue(cacheKey, out EventDto? cached))
            return new Response<EventDto>(HttpStatusCode.OK, "Success", cached!);

        var @event = await _context.Events
            .Include(e => e.EventType)
            .Include(e => e.Creator)
            .Include(e => e.Participants)
            .ThenInclude(p => p.User)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (@event == null)
            return new Response<EventDto>(HttpStatusCode.NotFound, "Мероприятие не найдено");

        var result = _mapper.Map<EventDto>(@event);
        result.CurrentParticipants = @event.Participants?.Count(p => !p.IsWaitlist) ?? 0;

        _cache.Set(cacheKey, result, TimeSpan.FromMinutes(5));

        return new Response<EventDto>(HttpStatusCode.OK, "Success", result);
    }

    public async Task<Response<List<EventDto>>> GetUpcomingEventsAsync(int days = 30)
    {
        var cacheKey = $"upcoming_events_{days}";

        if (_cache.TryGetValue(cacheKey, out List<EventDto>? cached))
            return new Response<List<EventDto>>(HttpStatusCode.OK, "Success", cached!);

        var endDate = DateTime.UtcNow.AddDays(days);
        
        var events = await _context.Events
            .Include(e => e.EventType)
            .Where(e => e.IsPublished && 
                       e.Status == "Planned" &&
                       e.StartDate >= DateTime.UtcNow && 
                       e.StartDate <= endDate)
            .OrderBy(e => e.StartDate)
            .Take(20)
            .ToListAsync();

        var result = _mapper.Map<List<EventDto>>(events);
        _cache.Set(cacheKey, result, TimeSpan.FromHours(1));

        return new Response<List<EventDto>>(HttpStatusCode.OK, "Success", result);
    }

    public async Task<Response<List<EventDto>>> GetUserEventsAsync(int userId)
    {
        var userEvents = await _context.EventParticipants
            .Include(p => p.Event)
            .ThenInclude(e => e.EventType)
            .Where(p => p.UserId == userId)
            .Select(p => p.Event)
            .Distinct()
            .ToListAsync();

        var result = _mapper.Map<List<EventDto>>(userEvents);
        return new Response<List<EventDto>>(HttpStatusCode.OK, "Success", result);
    }

    public async Task<Response<EventDto>> CreateEventAsync(CreateEventDto dto, int creatorId)
    {
        try
        {
            // Валидация дат
            if (dto.StartDate >= dto.EndDate)
                return new Response<EventDto>(HttpStatusCode.BadRequest, "Дата окончания должна быть позже даты начала");

            if (dto.StartDate < DateTime.UtcNow.AddDays(-1))
                return new Response<EventDto>(HttpStatusCode.BadRequest, "Нельзя создавать мероприятия в прошлом");

            // Проверка на количество мероприятий в день
            var eventsCount = await _context.Events
                .CountAsync(e => e.CreatorId == creatorId && 
                                e.StartDate.Date == dto.StartDate.Date);

            if (eventsCount >= _settings.MaxEventsPerDay)
                return new Response<EventDto>(HttpStatusCode.BadRequest, $"Нельзя создавать больше {_settings.MaxEventsPerDay} мероприятий в день");

            var @event = new Event
            {
                Title = dto.Title,
                Description = dto.Description,
                ShortDescription = dto.ShortDescription,
                EventTypeId = dto.EventTypeId,
                Image = dto.Image,
                Gallery = dto.Gallery != null ? JsonSerializer.Serialize(dto.Gallery) : null,
                StartDate = dto.StartDate.ToUniversalTime(),
                EndDate = dto.EndDate.ToUniversalTime(),
                IsAllDay = dto.IsAllDay,
                Location = dto.Location,
                OnlineLink = dto.OnlineLink,
                MaxParticipants = dto.MaxParticipants,
                IsRegistrationRequired = dto.IsRegistrationRequired,
                RegistrationDeadline = dto.RegistrationDeadline?.ToUniversalTime(),
                Price = dto.Price,
                PriceDescription = dto.PriceDescription,
                TargetGroups = dto.TargetGroups != null ? JsonSerializer.Serialize(dto.TargetGroups) : null,
                Tags = dto.Tags != null ? JsonSerializer.Serialize(dto.Tags) : null,
                CreatorId = creatorId,
                Status = "Planned",
                IsPublished = dto.IsPublished,
                CreatedAt = DateTime.UtcNow
            };

            _context.Events.Add(@event);
            await _context.SaveChangesAsync();

            ClearEventCache();

            var result = _mapper.Map<EventDto>(@event);
            return new Response<EventDto>(HttpStatusCode.Created, "Мероприятие создано", result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка создания мероприятия");
            return new Response<EventDto>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    public async Task<Response<EventDto>> UpdateEventAsync(int id, UpdateEventDto dto, int userId)
    {
        try
        {
            var @event = await _context.Events.FindAsync(id);
            if (@event == null)
                return new Response<EventDto>(HttpStatusCode.NotFound, "Мероприятие не найдено");

            // Проверка прав
            if (@event.CreatorId != userId && !await IsAdminAsync(userId))
                return new Response<EventDto>(HttpStatusCode.Forbidden, "Нет прав на редактирование");

            // Нельзя редактировать прошедшие мероприятия
            if (@event.EndDate < DateTime.UtcNow)
                return new Response<EventDto>(HttpStatusCode.BadRequest, "Нельзя редактировать прошедшие мероприятия");

            @event.Title = dto.Title;
            @event.Description = dto.Description;
            @event.ShortDescription = dto.ShortDescription;
            @event.EventTypeId = dto.EventTypeId;
            @event.Image = dto.Image;
            @event.Gallery = dto.Gallery != null ? JsonSerializer.Serialize(dto.Gallery) : null;
            @event.StartDate = dto.StartDate.ToUniversalTime();
            @event.EndDate = dto.EndDate.ToUniversalTime();
            @event.IsAllDay = dto.IsAllDay;
            @event.Location = dto.Location;
            @event.OnlineLink = dto.OnlineLink;
            @event.MaxParticipants = dto.MaxParticipants;
            @event.IsRegistrationRequired = dto.IsRegistrationRequired;
            @event.RegistrationDeadline = dto.RegistrationDeadline?.ToUniversalTime();
            @event.Price = dto.Price;
            @event.PriceDescription = dto.PriceDescription;
            @event.TargetGroups = dto.TargetGroups != null ? JsonSerializer.Serialize(dto.TargetGroups) : null;
            @event.Tags = dto.Tags != null ? JsonSerializer.Serialize(dto.Tags) : null;
            @event.IsPublished = dto.IsPublished;
            @event.Status = dto.Status;
            @event.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            ClearEventCache(id);

            var result = _mapper.Map<EventDto>(@event);
            return new Response<EventDto>(HttpStatusCode.OK, "Мероприятие обновлено", result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка обновления мероприятия");
            return new Response<EventDto>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    public async Task<Response<bool>> DeleteEventAsync(int id, int userId)
    {
        try
        {
            var @event = await _context.Events
                .Include(e => e.Participants)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (@event == null)
                return new Response<bool>(HttpStatusCode.NotFound, "Мероприятие не найдено");

            // Проверка прав
            if (@event.CreatorId != userId && !await IsAdminAsync(userId))
                return new Response<bool>(HttpStatusCode.Forbidden, "Нет прав на удаление");

            // Удаляем всех участников
            if (@event.Participants != null && @event.Participants.Any())
            {
                _context.EventParticipants.RemoveRange(@event.Participants);
            }

            _context.Events.Remove(@event);
            await _context.SaveChangesAsync();

            ClearEventCache(id);

            return new Response<bool>(HttpStatusCode.OK, "Мероприятие удалено", true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка удаления мероприятия");
            return new Response<bool>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    public async Task<Response<bool>> CancelEventAsync(int id, string reason, int userId)
    {
        try
        {
            var @event = await _context.Events.FindAsync(id);
            if (@event == null)
                return new Response<bool>(HttpStatusCode.NotFound, "Мероприятие не найдено");

            if (@event.CreatorId != userId && !await IsAdminAsync(userId))
                return new Response<bool>(HttpStatusCode.Forbidden, "Нет прав на отмену");

            @event.Status = "Cancelled";
            @event.UpdatedAt = DateTime.UtcNow;
            
            // TODO: Отправить уведомления участникам
            
            await _context.SaveChangesAsync();

            ClearEventCache(id);

            return new Response<bool>(HttpStatusCode.OK, "Мероприятие отменено", true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка отмены мероприятия");
            return new Response<bool>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    public async Task<Response<bool>> RegisterForEventAsync(int eventId, int userId)
    {
        try
        {
            var @event = await _context.Events
                .Include(e => e.Participants)
                .FirstOrDefaultAsync(e => e.Id == eventId);

            if (@event == null)
                return new Response<bool>(HttpStatusCode.NotFound, "Мероприятие не найдено");

            // Проверка статуса
            if (@event.Status != "Planned")
                return new Response<bool>(HttpStatusCode.BadRequest, "Мероприятие уже завершено или отменено");

            // Проверка дедлайна регистрации
            if (@event.RegistrationDeadline.HasValue && @event.RegistrationDeadline < DateTime.UtcNow)
                return new Response<bool>(HttpStatusCode.BadRequest, "Регистрация на мероприятие закрыта");

            // Проверка, не зарегистрирован ли уже
            if (@event.Participants != null && @event.Participants.Any(p => p.UserId == userId))
                return new Response<bool>(HttpStatusCode.BadRequest, "Вы уже зарегистрированы на это мероприятие");

            // Проверка лимита участников
            var currentParticipants = @event.Participants?.Count(p => !p.IsWaitlist) ?? 0;
            bool isWaitlist = @event.MaxParticipants.HasValue && currentParticipants >= @event.MaxParticipants.Value;

            var participant = new EventParticipant
            {
                EventId = eventId,
                UserId = userId,
                RegisteredAt = DateTime.UtcNow,
                IsWaitlist = isWaitlist
            };

            _context.EventParticipants.Add(participant);
            await _context.SaveChangesAsync();

            ClearEventCache(eventId);

            var message = isWaitlist 
                ? "Вы добавлены в лист ожидания" 
                : "Вы успешно зарегистрированы на мероприятие";

            return new Response<bool>(HttpStatusCode.OK, message, true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка регистрации на мероприятие");
            return new Response<bool>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    public async Task<Response<bool>> UnregisterFromEventAsync(int eventId, int userId)
    {
        try
        {
            var participant = await _context.EventParticipants
                .FirstOrDefaultAsync(p => p.EventId == eventId && p.UserId == userId);

            if (participant == null)
                return new Response<bool>(HttpStatusCode.NotFound, "Вы не зарегистрированы на это мероприятие");

            var @event = await _context.Events.FindAsync(eventId);
            if (@event == null)
                return new Response<bool>(HttpStatusCode.NotFound, "Мероприятие не найдено");

            // Нельзя отменить регистрацию, если мероприятие уже прошло
            if (@event.StartDate < DateTime.UtcNow)
                return new Response<bool>(HttpStatusCode.BadRequest, "Нельзя отменить регистрацию на прошедшее мероприятие");

            _context.EventParticipants.Remove(participant);
            await _context.SaveChangesAsync();

            ClearEventCache(eventId);

            return new Response<bool>(HttpStatusCode.OK, "Регистрация отменена", true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка отмены регистрации");
            return new Response<bool>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    public async Task<Response<List<EventParticipantDto>>> GetEventParticipantsAsync(int eventId)
    {
        var participants = await _context.EventParticipants
            .Include(p => p.User)
            .Where(p => p.EventId == eventId)
            .OrderBy(p => p.IsWaitlist)
            .ThenBy(p => p.RegisteredAt)
            .ToListAsync();

        var result = _mapper.Map<List<EventParticipantDto>>(participants);
        return new Response<List<EventParticipantDto>>(HttpStatusCode.OK, "Success", result);
    }

    public async Task<Response<bool>> MarkAttendanceAsync(int eventId, int participantId, bool attended)
    {
        try
        {
            var participant = await _context.EventParticipants
                .FirstOrDefaultAsync(p => p.Id == participantId && p.EventId == eventId);

            if (participant == null)
                return new Response<bool>(HttpStatusCode.NotFound, "Участник не найден");

            participant.Attended = attended;
            participant.AttendedAt = attended ? DateTime.UtcNow : null;

            await _context.SaveChangesAsync();

            ClearEventCache(eventId);

            return new Response<bool>(HttpStatusCode.OK, "Посещаемость отмечена", true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка отметки посещаемости");
            return new Response<bool>(HttpStatusCode.InternalServerError, $"Ошибка: {ex.Message}");
        }
    }

    public async Task<Response<List<EventTypeDto>>> GetEventTypesAsync()
    {
        var cacheKey = "event_types";

        if (_cache.TryGetValue(cacheKey, out List<EventTypeDto>? cached))
            return new Response<List<EventTypeDto>>(HttpStatusCode.OK, "Success", cached!);

        var types = await _context.EventTypes
            .OrderBy(t => t.Name)
            .ToListAsync();

        var result = _mapper.Map<List<EventTypeDto>>(types);
        _cache.Set(cacheKey, result, TimeSpan.FromHours(24));

        return new Response<List<EventTypeDto>>(HttpStatusCode.OK, "Success", result);
    }

    private async Task<bool> IsAdminAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId);
        return user?.Role == "Admin";
    }

    private void ClearEventCache(int? specificId = null)
    {
        if (specificId.HasValue)
        {
            _cache.Remove($"event_{specificId}");
        }
        
        _cache.Remove("upcoming_events_30");
        _cache.Remove("event_types");
        // Очистка кеша фильтров - слишком много вариантов, пропускаем
    }
}