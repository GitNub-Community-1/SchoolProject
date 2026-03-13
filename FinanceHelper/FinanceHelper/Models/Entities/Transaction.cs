using FinanceHelper.Models.Enums;

namespace FinanceHelper.Models.Entities;
public class Transaction
{
    public int Id { get; set; }
    public decimal  Amount { get; set; } 
    public string? Comment { get; set; }
    public DateTime Timestamp { get; set; }
    public int WalletId { get; set; }
    public virtual Wallet Wallet { get; set; }
    public CategoryType Type { get; set; }
    public int CategoryId {get;set;}
    public virtual Category Category { get; set; } 
    public int UserId { get; set; }
    public virtual User User { get; set; }
}