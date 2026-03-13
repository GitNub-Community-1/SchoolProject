using System;

namespace FinanceHelper.Models.Dtos;

public enum MessageType
{
    Error,
    Warning,
    Success
}

public class MessageResponse
{
    public bool IsSuccess { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public MessageType Type { get; set; } = MessageType.Error;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
