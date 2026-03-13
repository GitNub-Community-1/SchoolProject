using FinanceHelper.Models.Entities;
using SchoolProject.Models.DTOs;
using SchoolProject.Models.Filters;
using WebAPIWithJWTAndIdentity.Response;

namespace SchoolProject.Services.Interfaces;

public interface IEventService
{
    // Получение мероприятий
    Task<Response<PagedResult<EventDto>>> GetEventsAsync(EventFilterDto filter, int page = 1, int pageSize = 20);
    Task<Response<EventDto>> GetEventByIdAsync(int id);
    Task<Response<List<EventDto>>> GetUpcomingEventsAsync(int days = 30);
    Task<Response<List<EventDto>>> GetUserEventsAsync(int userId);

    // Управление мероприятиями
    Task<Response<EventDto>> CreateEventAsync(CreateEventDto dto, int creatorId);
    Task<Response<EventDto>> UpdateEventAsync(int id, UpdateEventDto dto, int userId);
    Task<Response<bool>> DeleteEventAsync(int id, int userId);
    Task<Response<bool>> CancelEventAsync(int id, string reason, int userId);

    // Участие
    Task<Response<bool>> RegisterForEventAsync(int eventId, int userId);
    Task<Response<bool>> UnregisterFromEventAsync(int eventId, int userId);
    Task<Response<List<EventParticipantDto>>> GetEventParticipantsAsync(int eventId);
    Task<Response<bool>> MarkAttendanceAsync(int eventId, int participantId, bool attended);

    // Типы мероприятий
    Task<Response<List<EventTypeDto>>> GetEventTypesAsync();
}