namespace FinanceHelper.Models.Dtos;

public class TransactionFilters
{
    public int UserId { get; set; }
    public DateTime? FromDate { get; set; } = null;
    public DateTime? ToDate { get; set; } = null;
    public int? WalletId { get; set; } = null;
    public int? CategoryId { get; set; } = null;
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;  
}