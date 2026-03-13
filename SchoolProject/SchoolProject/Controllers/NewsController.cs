using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolProject.Models.DTOs;
using SchoolProject.Services.Interfaces;
using System.Security.Claims;
using FinanceHelper.Models.Entities;
using WebAPIWithJWTAndIdentity.Response;

namespace SchoolProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NewsController : ControllerBase
{
    private readonly INewsService _newsService;

    public NewsController(INewsService newsService)
    {
        _newsService = newsService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<Response<PagedResult<NewsDto>>>> GetNews(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var response = await _newsService.GetNewsAsync(page, pageSize);
        return Ok(response);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<Response<NewsDto>>> GetNewsById(int id)
    {
        var response = await _newsService.GetNewsByIdAsync(id);
        return Ok(response);
    }

    [HttpGet("categories")]
    [AllowAnonymous]
    public async Task<ActionResult<Response<List<NewsCategoryDto>>>> GetCategories()
    {
        var response = await _newsService.GetCategoriesAsync();
        return Ok(response);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<Response<NewsDto>>> CreateNews(CreateNewsDto dto)
    {
        var authorId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var response = await _newsService.CreateNewsAsync(dto, authorId);
        return Ok(response);
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<ActionResult<Response<NewsDto>>> UpdateNews(int id, UpdateNewsDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var response = await _newsService.UpdateNewsAsync(id, dto, userId);
        return Ok(response);
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<ActionResult<Response<bool>>> DeleteNews(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var response = await _newsService.DeleteNewsAsync(id, userId);
        return Ok(response);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/pin")]
    public async Task<ActionResult<Response<bool>>> PinNews(int id, [FromQuery] bool isPinned)
    {
        var response = await _newsService.PinNewsAsync(id, isPinned);
        return Ok(response);
    }
}

[ApiController]
[Route("api/[controller]")]
public class AnnouncementController : ControllerBase
{
    private readonly INewsService _newsService;

    public AnnouncementController(INewsService newsService)
    {
        _newsService = newsService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<Response<PagedResult<AnnouncementDto>>>> GetAnnouncements(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] bool onlyActive = true)
    {
        var response = await _newsService.GetAnnouncementsAsync(page, pageSize, onlyActive);
        return Ok(response);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<Response<AnnouncementDto>>> GetAnnouncement(int id)
    {
        var response = await _newsService.GetAnnouncementByIdAsync(id);
        return Ok(response);
    }

    [Authorize(Roles = "Admin,Teacher")]
    [HttpPost]
    public async Task<ActionResult<Response<AnnouncementDto>>> CreateAnnouncement(CreateAnnouncementDto dto)
    {
        var authorId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var response = await _newsService.CreateAnnouncementAsync(dto, authorId);
        return Ok(response);
    }

    [Authorize(Roles = "Admin,Teacher")]
    [HttpPut("{id}")]
    public async Task<ActionResult<Response<AnnouncementDto>>> UpdateAnnouncement(int id, UpdateAnnouncementDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var response = await _newsService.UpdateAnnouncementAsync(id, dto, userId);
        return Ok(response);
    }

    [Authorize(Roles = "Admin,Teacher")]
    [HttpDelete("{id}")]
    public async Task<ActionResult<Response<bool>>> DeleteAnnouncement(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var response = await _newsService.DeleteAnnouncementAsync(id, userId);
        return Ok(response);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/urgent")]
    public async Task<ActionResult<Response<bool>>> MarkAsUrgent(int id, [FromQuery] bool isUrgent)
    {
        var response = await _newsService.MarkAsUrgentAsync(id, isUrgent);
        return Ok(response);
    }
}