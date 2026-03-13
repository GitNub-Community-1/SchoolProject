namespace FinanceHelper.Models.Entities;

public class Question
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string QuestionText { get; set; }
    public string? Answer { get; set; }
    public int? UserId { get; set; }
    public Guid? UserGuid { get; set; }
    public bool IsAnswered { get; set; } = false;
    public DateTime? AnsweredAt { get; set; }
    public int? AnsweredByAdminId { get; set; }
}