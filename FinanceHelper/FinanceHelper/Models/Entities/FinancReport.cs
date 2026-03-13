namespace FinanceHelper.Models.Entities;

public class FinancialReport
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public virtual User User { get; set; } = null!;
}