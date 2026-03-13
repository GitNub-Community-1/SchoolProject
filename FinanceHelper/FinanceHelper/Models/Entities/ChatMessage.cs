public class ChatMessage
{
    public int Id { get; set; }
    public int ChatSessionId { get; set; }
    public ChatSession ChatSession { get; set; }
    public string Role { get; set; } // "user" или "assistant"
    public string Content { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}