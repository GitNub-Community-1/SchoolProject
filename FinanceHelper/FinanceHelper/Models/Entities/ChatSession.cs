using FinanceHelper.Models.Dtos;
using FinanceHelper.Models.Entities;

public class ChatSession
{
    public int Id { get; set; }
    public string Title { get; set; } = "Новый чат";
    public int UserId { get; set; }
    public User User { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Связь One-to-Many: У одного сеанса много сообщений
    public List<ChatMessage> Messages { get; set; } = new();
}