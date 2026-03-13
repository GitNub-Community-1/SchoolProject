namespace FinanceHelper.Models.Entities;

public class AIInsight
{
    public int Id { get; set; }
    public int TransactionId { get; set; }
    public Transaction  Transaction { get; set; }
    public string ThinkingProcess {get;set;}
    public string FinalResponse {get;set;}
    public DateTime CreatedAt { get; set; }
}