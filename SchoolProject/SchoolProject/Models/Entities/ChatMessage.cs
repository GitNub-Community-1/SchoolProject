namespace SchoolProject.Models.Entities;

public class ChatMessage
{
    public int Id { get; set; }
    public int ChatSessionId { get; set; }
    public virtual ChatSession ChatSession { get; set; }
    
    public string Role { get; set; } 
    public string Content { get; set; }
    

    public string? ThinkingProcess { get; set; } 
    
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}