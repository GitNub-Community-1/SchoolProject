using FinanceHelper.Models.Entities;
using SchoolProject.Models.Entities;

public class ChatSession
{
    public int Id { get; set; }
    public string Title { get; set; } = "Новый чат";
    public int UserId { get; set; }
    
    public virtual User User { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
  
    public virtual List<ChatMessage> ChatMessages { get; set; } = new();
}