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
[Authorize]
public class QuestionController : ControllerBase
{
    private readonly IQuestionService _questionService;

    public QuestionController(IQuestionService questionService)
    {
        _questionService = questionService;
    }

    private int GetUserId()
    {
        return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
    }

    [HttpGet("my")]
    public async Task<ActionResult<Response<List<QuestionDto>>>> GetMyQuestions()
    {
        var userId = GetUserId();
        var response = await _questionService.GetQuestionsSignedUsersAsync(userId);
        return Ok(response);
    }

    [HttpGet("my/paged")]
    public async Task<ActionResult<Response<PagedResult<QuestionDto>>>> GetMyQuestionsPaged(
        [FromQuery] int page = 1, 
        [FromQuery] int pageSize = 20)
    {
        var userId = GetUserId();
        var response = await _questionService.GetQuestionsSignedUsersPagedAsync(userId, page, pageSize);
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Response<QuestionDto>>> GetQuestion(int id)
    {
        var userId = GetUserId();
        var response = await _questionService.GetQuestionByIdAsync(id, userId);
        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<Response<QuestionDto>>> CreateQuestion(QuestionCreatDto dto)
    {
        var userId = GetUserId();
        var response = await _questionService.AddQuestionAsync(dto, userId);
        return Ok(response);
    }

    [HttpPut]
    public async Task<ActionResult<Response<QuestionDto>>> UpdateQuestion(QuestionDto dto)
    {
        var userId = GetUserId();
        var response = await _questionService.UpdateQuestionAsync(dto, userId);
        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Response<string>>> DeleteQuestion(int id)
    {
        var userId = GetUserId();
        var response = await _questionService.DeleteQuestionAsync(id, userId);
        return Ok(response);
    }
}

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminQuestionController : ControllerBase
{
    private readonly IQuestionService _questionService;

    public AdminQuestionController(IQuestionService questionService)
    {
        _questionService = questionService;
    }

    [HttpGet]
    public async Task<ActionResult<Response<PagedResult<QuestionDto>>>> GetAllQuestions(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] bool? isAnswered = null,
        [FromQuery] int? userId = null)
    {
        var response = await _questionService.GetAllQuestionsForAdminPagedAsync(page, pageSize, isAnswered, userId);
        return Ok(response);
    }

    [HttpPost("{id}/answer")]
    public async Task<ActionResult<Response<QuestionDto>>> AnswerQuestion(int id, SetAnswerDto dto)
    {
        dto.QuestionId = id;
        var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var response = await _questionService.SetQuestionAnswerAsync(dto, adminId);
        return Ok(response);
    }
}

[ApiController]
[Route("api/[controller]")]
public class GuestQuestionController : ControllerBase
{
    private readonly IQuestionService _questionService;

    public GuestQuestionController(IQuestionService questionService)
    {
        _questionService = questionService;
    }

    [HttpPost]
    public async Task<ActionResult<Response<QuestionDto>>> AskQuestion(QuestionCreatDto dto)
    {
        var guestId = Guid.NewGuid();
        // Для гостей сохраняем с Guid
        var response = await _questionService.AddQuestionAsync(dto, 0); // userId = 0 для гостей
        return Ok(response);
    }
}