using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolProject.Models.DTOs;
using SchoolProject.Services.Interfaces;
using System.Security.Claims;
using FinanceHelper.Models.Entities;
using SchoolProject.Models.Filters;
using WebAPIWithJWTAndIdentity.Response;

namespace SchoolProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventController(IEventService eventService)
    {
        _eventService = eventService;
    }

    private int GetUserId()
    {
        var value = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return value != null ? int.Parse(value) : 0;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<Response<PagedResult<EventDto>>>> GetEvents(
        [FromQuery] EventFilterDto filter,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var response = await _eventService.GetEventsAsync(filter, page, pageSize);
        return Ok(response);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<Response<EventDto>>> GetEvent(int id)
    {
        var response = await _eventService.GetEventByIdAsync(id);
        return Ok(response);
    }

    [HttpGet("upcoming")]
    [AllowAnonymous]
    public async Task<ActionResult<Response<List<EventDto>>>> GetUpcomingEvents([FromQuery] int days = 30)
    {
        var response = await _eventService.GetUpcomingEventsAsync(days);
        return Ok(response);
    }

    [HttpGet("types")]
    [AllowAnonymous]
    public async Task<ActionResult<Response<List<EventTypeDto>>>> GetEventTypes()
    {
        var response = await _eventService.GetEventTypesAsync();
        return Ok(response);
    }

    [Authorize]
    [HttpGet("my")]
    public async Task<ActionResult<Response<List<EventDto>>>> GetMyEvents()
    {
        var userId = GetUserId();
        var response = await _eventService.GetUserEventsAsync(userId);
        return Ok(response);
    }

    [Authorize(Roles = "Admin,Teacher")]
    [HttpPost]
    public async Task<ActionResult<Response<EventDto>>> CreateEvent(CreateEventDto dto)
    {
        var creatorId = GetUserId();
        var response = await _eventService.CreateEventAsync(dto, creatorId);
        return Ok(response);
    }

    [Authorize(Roles = "Admin,Teacher")]
    [HttpPut("{id}")]
    public async Task<ActionResult<Response<EventDto>>> UpdateEvent(int id, UpdateEventDto dto)
    {
        var userId = GetUserId();
        var response = await _eventService.UpdateEventAsync(id, dto, userId);
        return Ok(response);
    }

    [Authorize(Roles = "Admin,Teacher")]
    [HttpDelete("{id}")]
    public async Task<ActionResult<Response<bool>>> DeleteEvent(int id)
    {
        var userId = GetUserId();
        var response = await _eventService.DeleteEventAsync(id, userId);
        return Ok(response);
    }

    [Authorize(Roles = "Admin,Teacher")]
    [HttpPost("{id}/cancel")]
    public async Task<ActionResult<Response<bool>>> CancelEvent(int id, [FromBody] string reason)
    {
        var userId = GetUserId();
        var response = await _eventService.CancelEventAsync(id, reason, userId);
        return Ok(response);
    }

    [Authorize]
    [HttpPost("{id}/register")]
    public async Task<ActionResult<Response<bool>>> RegisterForEvent(int id)
    {
        var userId = GetUserId();
        var response = await _eventService.RegisterForEventAsync(id, userId);
        return Ok(response);
    }

    [Authorize]
    [HttpPost("{id}/unregister")]
    public async Task<ActionResult<Response<bool>>> UnregisterFromEvent(int id)
    {
        var userId = GetUserId();
        var response = await _eventService.UnregisterFromEventAsync(id, userId);
        return Ok(response);
    }

    [Authorize(Roles = "Admin,Teacher")]
    [HttpGet("{id}/participants")]
    public async Task<ActionResult<Response<List<EventParticipantDto>>>> GetParticipants(int id)
    {
        var response = await _eventService.GetEventParticipantsAsync(id);
        return Ok(response);
    }

    [Authorize(Roles = "Admin,Teacher")]
    [HttpPost("{id}/attendance/{participantId}")]
    public async Task<ActionResult<Response<bool>>> MarkAttendance(int id, int participantId, [FromQuery] bool attended)
    {
        var response = await _eventService.MarkAttendanceAsync(id, participantId, attended);
        return Ok(response);
    }
}