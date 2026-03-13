using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolProject.Models.DTOs;
using SchoolProject.Services.Interfaces;
using System.Security.Claims;
using WebAPIWithJWTAndIdentity.Response;

namespace SchoolProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AIController : ControllerBase
{
    private readonly IAIService _aiService;

    public AIController(IAIService aiService)
    {
        _aiService = aiService;
    }

    [HttpPost("ask")]
    [AllowAnonymous]
    public async Task<ActionResult<Response<ChatMessageDto>>> AskQuestion([FromBody] string question)
    {
        // Для гостей - без сохранения истории
        var guestId = Guid.NewGuid();
        var response = await _aiService.AskQuestionAsync(question, guestId);
        return Ok(response);
    }

    [Authorize]
    [HttpPost("chat/create")]
    public async Task<ActionResult<Response<ChatSessionDto>>> CreateChat([FromBody] string? initialMessage)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var response = await _aiService.CreateChatSessionAsync(userId, initialMessage);
        return Ok(response);
    }

    [Authorize]
    [HttpGet("chat/my")]
    public async Task<ActionResult<Response<List<ChatSessionDto>>>> GetMyChats()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var response = await _aiService.GetUserChatSessionsAsync(userId);
        return Ok(response);
    }

    [Authorize]
    [HttpGet("chat/{sessionId}")]
    public async Task<ActionResult<Response<ChatSessionDto>>> GetChat(int sessionId)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var response = await _aiService.GetChatSessionAsync(sessionId, userId);
        return Ok(response);
    }

    [Authorize]
    [HttpGet("chat/{sessionId}/messages")]
    public async Task<ActionResult<Response<List<ChatMessageDto>>>> GetChatMessages(int sessionId)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var response = await _aiService.GetChatMessagesAsync(sessionId, userId);
        return Ok(response);
    }

    [Authorize]
    [HttpPost("chat/{sessionId}/send")]
    public async Task<ActionResult<Response<ChatMessageDto>>> SendMessage(int sessionId, [FromBody] string message)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var response = await _aiService.SendMessageAsync(sessionId, message, userId);
        return Ok(response);
    }

    [Authorize]
    [HttpDelete("chat/{sessionId}")]
    public async Task<ActionResult<Response<bool>>> DeleteChat(int sessionId)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var response = await _aiService.DeleteChatSessionAsync(sessionId, userId);
        return Ok(response);
    }

    [Authorize]
    [HttpPut("chat/{sessionId}/rename")]
    public async Task<ActionResult<Response<ChatSessionDto>>> RenameChat(int sessionId, [FromBody] string newTitle)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var response = await _aiService.RenameChatSessionAsync(sessionId, newTitle, userId);
        return Ok(response);
    }
}

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminAIController : ControllerBase
{
    private readonly IAIService _aiService;

    public AdminAIController(IAIService aiService)
    {
        _aiService = aiService;
    }

    [HttpPost("document/load")]
    public async Task<ActionResult<Response<bool>>> LoadDocument([FromBody] string filePath)
    {
        var response = await _aiService.LoadDocumentAsync(filePath);
        return Ok(response);
    }

    [HttpPost("document/reload-all")]
    public async Task<ActionResult<Response<bool>>> ReloadAllDocuments()
    {
        var response = await _aiService.ReloadAllDocumentsAsync();
        return Ok(response);
    }

    [HttpGet("documents")]
    public async Task<ActionResult<Response<List<DocumentInfoDto>>>> GetAllDocuments()
    {
        var response = await _aiService.GetAllDocumentsInfoAsync();
        return Ok(response);
    }
}