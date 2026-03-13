using FinanceHelper.Models.Enums;

namespace FinanceHelper.Models.Dtos;

public class WalletSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public Currency Currency { get; set; }
    public string ColorHex { get; set; } = string.Empty;
}