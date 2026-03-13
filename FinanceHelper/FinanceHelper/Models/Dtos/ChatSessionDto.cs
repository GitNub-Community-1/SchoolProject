using FinanceHelper.Models.Dtos;
using FinanceHelper.Models.Entities;

public class ChatSessionDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "Новый чат";
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}