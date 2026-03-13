using FinanceHelper.Models.Enums;

namespace FinanceHelper.Models.Dtos;

public class TransactionDto
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public string? Comment { get; set; }
    public DateTime Date { get; set; }
    public CategoryType Type { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } 
    public int WalletId { get; set; }
    public string WalletName { get; set; }
}